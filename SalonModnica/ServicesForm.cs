using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace SalonModnica
{
    public partial class ServicesForm : Form
    {
        public ServicesForm()
        {
            InitializeComponent();
        }

        private void ServicesForm_Load(object sender, EventArgs e)
        {
            LoadServices();
        }

        private void LoadServices(string searchText = "")
        {
            try
            {
                DataTable table = new DataTable();
                using (MySqlConnection conn = DbConnection.GetConnection())
                {
                    conn.Open();
                    string sql = "SELECT id AS 'ID', name AS 'Наименование', price AS 'Цена', duration_min AS 'Длительность', category AS 'Категория' FROM services";

                    if (!string.IsNullOrEmpty(searchText))
                        sql += " WHERE name LIKE @search OR category LIKE @search";

                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {
                        if (!string.IsNullOrEmpty(searchText))
                            cmd.Parameters.AddWithValue("@search", "%" + searchText + "%");

                        MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
                        adapter.Fill(table);
                    }
                }
                dataGridViewServices.DataSource = table;
                dataGridViewServices.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dataGridViewServices.AllowUserToAddRows = false;
                dataGridViewServices.ReadOnly = true;
                dataGridViewServices.RowHeadersVisible = false; // Убираем серую полосу слева

                if (dataGridViewServices.Columns["ID"] != null)
                    dataGridViewServices.Columns["ID"].Visible = false; // Скрываем ID
            }
            catch (Exception ex) { MessageBox.Show("Ошибка: " + ex.Message); }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            LoadServices(txtSearch.Text.Trim());
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string name = Microsoft.VisualBasic.Interaction.InputBox("Введите название услуги:", "Новая услуга", "");
            if (string.IsNullOrEmpty(name)) return;

            string priceStr = Microsoft.VisualBasic.Interaction.InputBox("Введите цену (например, 2500):", "Новая услуга", "0");
            if (!decimal.TryParse(priceStr, out decimal price)) return;

            string durationStr = Microsoft.VisualBasic.Interaction.InputBox("Введите длительность в минутах:", "Новая услуга", "60");
            if (!int.TryParse(durationStr, out int duration)) return;

            string category = Microsoft.VisualBasic.Interaction.InputBox("Введите категорию (Парикмахерские, Ногтевой сервис, Косметология):", "Новая услуга", "Парикмахерские");
            if (string.IsNullOrEmpty(category)) return;

            try
            {
                using (MySqlConnection conn = DbConnection.GetConnection())
                {
                    conn.Open();
                    string sql = "INSERT INTO services (name, price, duration_min, category) VALUES (@name, @price, @dur, @cat)";
                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@name", name);
                        cmd.Parameters.AddWithValue("@price", price);
                        cmd.Parameters.AddWithValue("@dur", duration);
                        cmd.Parameters.AddWithValue("@cat", category);
                        cmd.ExecuteNonQuery();
                    }
                }
                MessageBox.Show("Услуга добавлена!");
                LoadServices();
            }
            catch (Exception ex) { MessageBox.Show("Ошибка: " + ex.Message); }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridViewServices.CurrentRow == null) return;
            if (MessageBox.Show("Удалить услугу?", "Подтверждение", MessageBoxButtons.YesNo) == DialogResult.No) return;

            try
            {
                int id = Convert.ToInt32(dataGridViewServices.CurrentRow.Cells["ID"].Value);
                using (MySqlConnection conn = DbConnection.GetConnection())
                {
                    conn.Open();
                    string sql = "DELETE FROM services WHERE id = @id";
                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.ExecuteNonQuery();
                    }
                }
                MessageBox.Show("Услуга удалена!");
                LoadServices();
            }
            catch (Exception ex) { MessageBox.Show("Ошибка: " + ex.Message); }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dataGridViewServices.CurrentRow == null) return;

            try
            {
                int id = Convert.ToInt32(dataGridViewServices.CurrentRow.Cells["ID"].Value);
                string currentName = dataGridViewServices.CurrentRow.Cells["Наименование"].Value.ToString();
                string currentPrice = dataGridViewServices.CurrentRow.Cells["Цена"].Value.ToString();

                string newName = Microsoft.VisualBasic.Interaction.InputBox("Введите новое название:", "Редактирование", currentName);
                if (string.IsNullOrEmpty(newName)) return;

                string newPriceStr = Microsoft.VisualBasic.Interaction.InputBox("Введите новую цену:", "Редактирование", currentPrice);
                if (!decimal.TryParse(newPriceStr, out decimal newPrice)) return;

                using (MySqlConnection conn = DbConnection.GetConnection())
                {
                    conn.Open();
                    string sql = "UPDATE services SET name = @name, price = @price WHERE id = @id";
                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@name", newName);
                        cmd.Parameters.AddWithValue("@price", newPrice);
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.ExecuteNonQuery();
                    }
                }
                MessageBox.Show("Услуга обновлена!");
                LoadServices();
            }
            catch (Exception ex) { MessageBox.Show("Ошибка: " + ex.Message); }
        }
    }
}