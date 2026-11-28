using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace SalonModnica
{
    public partial class UsersForm : Form
    {
        public UsersForm()
        {
            InitializeComponent();
        }

        private void UsersForm_Load(object sender, EventArgs e)
        {
            LoadUsers();
        }

        private void LoadUsers(string searchText = "")
        {
            try
            {
                DataTable table = new DataTable();
                using (MySqlConnection conn = DbConnection.GetConnection())
                {
                    conn.Open();

                    // Базовый запрос
                    string sql = "SELECT login AS 'Логин', full_name AS 'ФИО', specialization AS 'Специализация' FROM users WHERE is_active = 1";

                    // Если ввели текст для поиска, добавляем условие
                    if (!string.IsNullOrEmpty(searchText))
                    {
                        sql += " AND (full_name LIKE @search OR specialization LIKE @search)";
                    }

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
                dataGridViewUsers.DataSource = table;
                dataGridViewUsers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dataGridViewUsers.AllowUserToAddRows = false;
                dataGridViewUsers.ReadOnly = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки сотрудников: " + ex.Message);
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            LoadUsers(txtSearch.Text.Trim());
        }
    }
}