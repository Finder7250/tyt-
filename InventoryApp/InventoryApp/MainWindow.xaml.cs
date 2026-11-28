using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Data.SqlClient; // Это строка решит проблему с SqlCommand

namespace InventoryApp
{
    public partial class MainWindow : Window
    {
        // Если у вас обычный SQL Server, а не LocalDB, измените строку ниже!
        private readonly string connectionString = @"Server=(localdb)\MSSQLLocalDB;Database=CollegeInventoryQuest;Trusted_Connection=True;TrustServerCertificate=True;";

        private List<EquipmentRow> allEquipment = new List<EquipmentRow>();

        public MainWindow()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                // Загружаем кабинеты
                var rooms = new List<RoomRow>();
                using (var conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    var cmd = new SqlCommand("SELECT RoomID, RoomNumber FROM Rooms", conn);
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                            rooms.Add(new RoomRow { RoomID = reader.GetInt32(0), RoomNumber = reader.GetString(1) });
                    }
                }
                CmbRoomFilter.ItemsSource = rooms;
                CmbEditRoom.ItemsSource = rooms;

                // Загружаем сотрудников
                var employees = new List<EmployeeRow>();
                using (var conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    var cmd = new SqlCommand("SELECT EmployeeID, FullName FROM Employees", conn);
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                            employees.Add(new EmployeeRow { EmployeeID = reader.GetInt32(0), FullName = reader.GetString(1) });
                    }
                }
                CmbEditResp.ItemsSource = employees;

                // Загружаем оборудование
                RefreshEquipmentList();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка подключения к БД: " + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void RefreshEquipmentList(string? searchText = null, int? roomId = null)
        {
            string sql = @"
                SELECT e.EquipmentID, e.InventoryNumber, e.EquipmentName, r.RoomNumber, e.Status, emp.FullName,
                       ar.RoomNumber AS ActualRoomNumber, ic.Result,
                       (SELECT COUNT(*) FROM EquipmentMovements m WHERE m.EquipmentID = e.EquipmentID AND m.IsConfirmed = 0) AS UnconfirmedCount
                FROM Equipment e
                LEFT JOIN Rooms r ON e.CurrentRoomID = r.RoomID
                LEFT JOIN Employees emp ON e.ResponsibleID = emp.EmployeeID
                LEFT JOIN InventoryChecks ic ON ic.EquipmentID = e.EquipmentID
                LEFT JOIN Rooms ar ON ic.ActualRoomID = ar.RoomID
                WHERE (@search IS NULL OR e.InventoryNumber LIKE @search OR e.EquipmentName LIKE @search)
                  AND (@roomId IS NULL OR e.CurrentRoomID = @roomId)
                ORDER BY e.InventoryNumber";

            allEquipment.Clear();
            using (var conn = new SqlConnection(connectionString))
            {
                conn.Open();
                var cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@search", (object?)(string.IsNullOrEmpty(searchText) ? null : "%" + searchText + "%") ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@roomId", (object?)roomId ?? DBNull.Value);

                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        allEquipment.Add(new EquipmentRow
                        {
                            EquipmentID = reader.GetInt32(0),
                            InventoryNumber = reader.GetString(1),
                            EquipmentName = reader.GetString(2),
                            RoomNumber = reader.IsDBNull(3) ? null : reader.GetString(3),
                            Status = reader.GetString(4),
                            ResponsibleName = reader.IsDBNull(5) ? null : reader.GetString(5),
                            ActualRoomNumber = reader.IsDBNull(6) ? null : reader.GetString(6),
                            CheckResult = reader.IsDBNull(7) ? null : reader.GetString(7),
                            HasUnconfirmedMovement = reader.GetInt32(8) > 0
                        });
                    }
                }
            }
            ApplyFilter();
        }

        private void ApplyFilter()
        {
            var filtered = allEquipment;
            if (ChkOnlyIssues.IsChecked == true)
            {
                filtered = filtered.Where(x => x.NeedsReview).ToList();
            }
            DgEquipment.ItemsSource = filtered;
        }

        private void BtnSearch_Click(object sender, RoutedEventArgs e)
        {
            int? roomId = CmbRoomFilter.SelectedValue as int?;
            RefreshEquipmentList(TxtSearch.Text.Trim(), roomId);
        }

        private void BtnReset_Click(object sender, RoutedEventArgs e)
        {
            TxtSearch.Text = "";
            CmbRoomFilter.SelectedIndex = -1;
            ChkOnlyIssues.IsChecked = false;
            RefreshEquipmentList();
        }

        private void ChkOnlyIssues_Changed(object sender, RoutedEventArgs e)
        {
            ApplyFilter();
        }

        private void DgEquipment_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (DgEquipment.SelectedItem is not EquipmentRow row) return;

            TxtCardTitle.Text = $"{row.InventoryNumber} — {row.EquipmentName}";
            LoadMovements(row.EquipmentID);

            CmbEditRoom.SelectedValue = row.RoomNumber == null ? null : ((IEnumerable<RoomRow>?)CmbEditRoom.ItemsSource)?.FirstOrDefault(r => r.RoomNumber == row.RoomNumber)?.RoomID;
            CmbEditResp.SelectedValue = row.ResponsibleName == null ? null : ((IEnumerable<EmployeeRow>?)CmbEditResp.ItemsSource)?.FirstOrDefault(emp => emp.FullName == row.ResponsibleName)?.EmployeeID;

            foreach (ComboBoxItem item in CmbEditStatus.Items)
            {
                if (item.Content.ToString() == row.Status) { CmbEditStatus.SelectedItem = item; break; }
            }

            using (var conn = new SqlConnection(connectionString))
            {
                conn.Open();
                var cmd = new SqlCommand("SELECT Notes FROM Equipment WHERE EquipmentID = @id", conn);
                cmd.Parameters.AddWithValue("@id", row.EquipmentID);
                var notes = cmd.ExecuteScalar();
                TxtEditNotes.Text = notes == DBNull.Value || notes == null ? "" : notes.ToString();
            }

            if (row.HasUnconfirmedMovement)
            {
                var res = MessageBox.Show(
                    $"ВНИМАНИЕ!\nПо оборудованию {row.InventoryNumber} в журнале есть неподтвержденное перемещение.\n\n" +
                    "Мы не будем менять карточку на основе неподтвержденных данных. История сохранена.\n\n" +
                    "Хотите продолжить редактирование вручную?",
                    "Требует проверки", MessageBoxButton.YesNo, MessageBoxImage.Warning);

                if (res == MessageBoxResult.No) DgEquipment.SelectedItem = null;
            }
        }

        private void LoadMovements(int equipmentId)
        {
            var list = new List<MovementRow>();
            string sql = @"
                SELECT m.FromRoomID, fr.RoomNumber, tr.RoomNumber, m.MovementDate, emp.FullName, m.MovementReason, m.IsConfirmed
                FROM EquipmentMovements m
                LEFT JOIN Rooms fr ON m.FromRoomID = fr.RoomID
                LEFT JOIN Rooms tr ON m.ToRoomID = tr.RoomID
                LEFT JOIN Employees emp ON m.EmployeeID = emp.EmployeeID
                WHERE m.EquipmentID = @id ORDER BY m.MovementDate DESC";

            using (var conn = new SqlConnection(connectionString))
            {
                conn.Open();
                var cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", equipmentId);
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new MovementRow
                        {
                            FromRoom = reader.IsDBNull(1) ? "—" : reader.GetString(1),
                            ToRoom = reader.IsDBNull(2) ? "—" : reader.GetString(2),
                            MovementDate = reader.GetDateTime(3),
                            EmployeeName = reader.IsDBNull(4) ? "—" : reader.GetString(4),
                            MovementReason = reader.GetString(5),
                            IsConfirmed = reader.GetBoolean(6)
                        });
                    }
                }
            }
            DgMovements.ItemsSource = list;
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (DgEquipment.SelectedItem is not EquipmentRow row) return;

            string newStatus = (CmbEditStatus.SelectedItem as ComboBoxItem)?.Content.ToString() ?? "В эксплуатации";
            int? newRoomId = CmbEditRoom.SelectedValue as int?;
            int? newRespId = CmbEditResp.SelectedValue as int?;

            var confirm = MessageBox.Show(
                $"Вы уверены, что хотите сохранить изменения для {row.InventoryNumber}?\n\n" +
                $"Статус: {newStatus}\n" +
                $"Примечание: {(string.IsNullOrWhiteSpace(TxtEditNotes.Text) ? "нет" : TxtEditNotes.Text)}",
                "Подтверждение сохранения", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (confirm != MessageBoxResult.Yes) return;

            try
            {
                using (var conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    var cmd = new SqlCommand(@"
                        UPDATE Equipment 
                        SET CurrentRoomID = @room, ResponsibleID = @resp, Status = @status, Notes = @notes
                        WHERE EquipmentID = @id", conn);

                    cmd.Parameters.AddWithValue("@room", (object?)newRoomId ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@resp", (object?)newRespId ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@status", newStatus);
                    cmd.Parameters.AddWithValue("@notes", string.IsNullOrWhiteSpace(TxtEditNotes.Text) ? DBNull.Value : (object)TxtEditNotes.Text);
                    cmd.Parameters.AddWithValue("@id", row.EquipmentID);

                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Изменения успешно сохранены в базе данных!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                RefreshEquipmentList(TxtSearch.Text.Trim(), CmbRoomFilter.SelectedValue as int?);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при сохранении: " + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }

    // Классы данных с добавленными "?" для совместимости с новыми версиями C#
    public class EquipmentRow
    {
        public int EquipmentID { get; set; }
        public string InventoryNumber { get; set; } = "";
        public string EquipmentName { get; set; } = "";
        public string? RoomNumber { get; set; }
        public string? ResponsibleName { get; set; }
        public string Status { get; set; } = "";
        public string? ActualRoomNumber { get; set; }
        public string? CheckResult { get; set; }
        public bool HasUnconfirmedMovement { get; set; }

        public bool NeedsReview => HasUnconfirmedMovement
            || (ActualRoomNumber != null && ActualRoomNumber != RoomNumber)
            || (CheckResult != null && CheckResult.Contains("Не обнаружено"));
    }

    public class MovementRow
    {
        public string? FromRoom { get; set; } = "";
        public string? ToRoom { get; set; } = "";
        public DateTime MovementDate { get; set; }
        public string? EmployeeName { get; set; } = "";
        public string MovementReason { get; set; } = "";
        public bool IsConfirmed { get; set; }
    }

    public class RoomRow { public int RoomID { get; set; } public string RoomNumber { get; set; } = ""; }
    public class EmployeeRow { public int EmployeeID { get; set; } public string FullName { get; set; } = ""; }
}