using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace SalonModnica
{
    public partial class ClientForm : Form
    {
        public ClientForm()
        {
            InitializeComponent();
        }

        // Этот метод срабатывает при открытии формы
        private void ClientForm_Load(object sender, EventArgs e)
        {
            // Показываем имя вошедшего пользователя (берем из сессии)
            lblWelcome.Text = $"Личный кабинет: {UserSession.FullName}";

            // Загружаем записи клиента
            LoadMyAppointments();
        }

        // Метод для загрузки записей из базы данных
        private void LoadMyAppointments()
        {
            try
            {
                DataTable table = new DataTable();
                using (MySqlConnection conn = DbConnection.GetConnection())
                {
                    conn.Open();
                    // SQL-запрос: берем записи только для текущего клиента
                    string sql = @"SELECT a.number AS 'Номер', 
                                          u.full_name AS 'Мастер',
                                          a.appointment_datetime AS 'Дата',
                                          a.status AS 'Статус',
                                          a.total_amount AS 'Сумма'
                                   FROM appointments a
                                   JOIN users u ON a.master_id = u.id
                                   WHERE a.client_id = @clientId
                                   ORDER BY a.appointment_datetime DESC";

                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {
                        // ID клиента берем из сессии (предполагаем, что они совпадают с ID пользователя)
                        cmd.Parameters.AddWithValue("@clientId", UserSession.UserId);
                        MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
                        adapter.Fill(table);
                    }
                }
                dataGridViewMyAppointments.DataSource = table;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки записей: " + ex.Message);
            }
        }

        // Обработчик кнопки "Выйти"
        private void btnLogout_Click(object sender, EventArgs e)
        {
            UserSession.Clear();
            this.Hide();
            new LoginForm().Show();
        }

        private void btnLogout_Click_1(object sender, EventArgs e)
        {
            // Спрашиваем подтверждение (по желанию)
            if (MessageBox.Show("Вы действительно хотите выйти?", "Выход", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                // 1. Очищаем данные текущего пользователя
                UserSession.Clear();

                // 2. Скрываем форму клиента
                this.Hide();

                // 3. Открываем форму входа заново
                LoginForm loginForm = new LoginForm();
                loginForm.Show();
            }
        }
    }
}