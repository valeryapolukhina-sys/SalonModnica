using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using Microsoft.VisualBasic;

namespace SalonModnica
{
    public partial class AppointmentsForm : Form
    {
        public AppointmentsForm()
        {
            InitializeComponent();
        }

        private void AppointmentsForm_Load(object sender, EventArgs e)
        {
            LoadAppointments();
        }

        private void LoadAppointments(string searchText = "")
        {
            try
            {
                DataTable table = new DataTable();
                using (MySqlConnection conn = DbConnection.GetConnection())
                {
                    conn.Open();

                    string sql = @"SELECT a.id, a.number AS 'Номер', 
                                  CONCAT(c.last_name, ' ', c.first_name) AS 'Клиент',
                                  u.full_name AS 'Мастер',
                                  a.appointment_datetime AS 'Дата',
                                  CASE a.status
                                  WHEN 'created' THEN 'Создана'
                                  WHEN 'confirmed' THEN 'Подтверждена'
                                  WHEN 'paid' THEN 'Оплачена'
                                  WHEN 'closed' THEN 'Закрыта'
                                  WHEN 'cancelled' THEN 'Отменена'
                                  ELSE a.status
                                  END AS 'Статус',
                                  a.total_amount AS 'Сумма'
                           FROM appointments a
                           JOIN clients c ON a.client_id = c.id
                           JOIN users u ON a.master_id = u.id";

                    // Если передан текст для поиска — добавляем условие
                    if (!string.IsNullOrEmpty(searchText))
                    {
                        sql += " WHERE c.last_name LIKE @search OR a.number LIKE @search OR u.full_name LIKE @search";
                    }

                    sql += " ORDER BY a.appointment_datetime DESC";

                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {
                        if (!string.IsNullOrEmpty(searchText))
                        {
                            cmd.Parameters.AddWithValue("@search", "%" + searchText + "%");
                        }

                        MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
                        adapter.Fill(table);
                    }
                }
                dataGridViewAppointments.DataSource = table;
                dataGridViewAppointments.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dataGridViewAppointments.Dock = DockStyle.Fill;
                dataGridViewAppointments.AllowUserToAddRows = false;
                dataGridViewAppointments.ReadOnly = true;
                if (dataGridViewAppointments.Columns["id"] != null)
                {
                    dataGridViewAppointments.Columns["id"].Visible = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки записей: " + ex.Message);
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            LoadAppointments(txtSearch.Text.Trim());
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridViewAppointments.CurrentRow == null)
            {
                MessageBox.Show("Выберите запись для удаления!");
                return;
            }

            if (MessageBox.Show("Вы уверены, что хотите удалить эту запись?", "Подтверждение",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.No)
                return;

            try
            {
                // Берем ID из скрытой колонки
                int id = Convert.ToInt32(dataGridViewAppointments.CurrentRow.Cells["id"].Value);

                using (MySqlConnection conn = DbConnection.GetConnection())
                {
                    conn.Open();
                    string sql = "DELETE FROM appointments WHERE id = @id";
                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.ExecuteNonQuery();
                    }
                }
                MessageBox.Show("Запись успешно удалена!");
                LoadAppointments(); // Обновляем таблицу
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка удаления: " + ex.Message);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string number = Microsoft.VisualBasic.Interaction.InputBox("Введите номер записи (например, M-2025-100):", "Новая запись", "M-2025-");
            if (string.IsNullOrEmpty(number)) return;

            // Запрашиваем ID клиента (в реальном проекте здесь должен быть ComboBox)
            string clientIdStr = Microsoft.VisualBasic.Interaction.InputBox("Введите ID клиента (например, 1):", "Новая запись", "1");
            if (!int.TryParse(clientIdStr, out int clientId)) return;

            // Запрашиваем ID мастера
            string masterIdStr = Microsoft.VisualBasic.Interaction.InputBox("Введите ID мастера (например, 2):", "Новая запись", "2");
            if (!int.TryParse(masterIdStr, out int masterId)) return;

            try
            {
                using (MySqlConnection conn = DbConnection.GetConnection())
                {
                    conn.Open();
                    // По умолчанию ставим текущую дату и статус 'created'
                    string sql = @"INSERT INTO appointments (number, client_id, master_id, appointment_datetime, status, total_amount) 
                           VALUES (@num, @client, @master, NOW(), 'created', 0)";

                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@num", number);
                        cmd.Parameters.AddWithValue("@client", clientId);
                        cmd.Parameters.AddWithValue("@master", masterId);
                        cmd.ExecuteNonQuery();
                    }
                }
                MessageBox.Show("Запись успешно добавлена!");
                LoadAppointments();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка добавления: " + ex.Message);
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dataGridViewAppointments.CurrentRow == null)
            {
                MessageBox.Show("Выберите запись для редактирования!");
                return;
            }

            try
            {
                // 1. Получаем ID текущей записи из скрытой колонки
                int id = Convert.ToInt32(dataGridViewAppointments.CurrentRow.Cells["id"].Value);

                // 2. Берем текущий статус из таблицы (он теперь на русском!)
                string currentStatus = dataGridViewAppointments.CurrentRow.Cells["Статус"].Value.ToString();

                // 3. Спрашиваем у пользователя новый статус (на русском)
                string newStatusRu = Microsoft.VisualBasic.Interaction.InputBox(
                    "Введите новый статус записи:\n(Создана, Подтверждена, Оплачена, Закрыта, Отменена)",
                    "Редактирование записи",
                    currentStatus);

                // Если пользователь нажал "Отмена" или ничего не ввел — выходим
                if (string.IsNullOrEmpty(newStatusRu)) return;

                // 4. Переводим русский статус обратно в английский для базы данных (ENUM)
                string newStatusEng = "";
                if (newStatusRu == "Создана") newStatusEng = "created";
                else if (newStatusRu == "Подтверждена") newStatusEng = "confirmed";
                else if (newStatusRu == "Оплачена") newStatusEng = "paid";
                else if (newStatusRu == "Закрыта") newStatusEng = "closed";
                else if (newStatusRu == "Отменена") newStatusEng = "cancelled";
                else
                {
                    MessageBox.Show("Ошибка! Введите один из статусов: Создана, Подтверждена, Оплачена, Закрыта, Отменена.");
                    return;
                }

                // 5. Обновляем данные в базе
                using (MySqlConnection conn = DbConnection.GetConnection())
                {
                    conn.Open();
                    string sql = "UPDATE appointments SET status = @status WHERE id = @id";

                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@status", newStatusEng); // Отправляем английский статус
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Статус записи успешно обновлен!");
                LoadAppointments(); // Обновляем таблицу на экране
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка редактирования: " + ex.Message);
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {

        }

       
    }
}