using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace SalonModnica
{
    public partial class ConsumablesForm : Form
    {
        public ConsumablesForm()
        {
            InitializeComponent();
        }

        private void ConsumablesForm_Load(object sender, EventArgs e)
        {
            LoadConsumables();
        }

        private void LoadConsumables(string searchText = "")
        {
            try
            {
                DataTable table = new DataTable();
                using (MySqlConnection conn = DbConnection.GetConnection())
                {
                    conn.Open();

                    // SQL-запрос с русскими названиями колонок
                    string sql = "SELECT id AS 'ID', name AS 'Наименование', stock_qty AS 'Остаток', min_qty AS 'Мин. запас' FROM consumables";

                    if (!string.IsNullOrEmpty(searchText))
                    {
                        sql += " WHERE name LIKE @search";
                    }

                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {
                        if (!string.IsNullOrEmpty(searchText))
                            cmd.Parameters.AddWithValue("@search", "%" + searchText + "%");

                        MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
                        adapter.Fill(table);
                    }
                }

                dataGridViewConsumables.DataSource = table;
                dataGridViewConsumables.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dataGridViewConsumables.AllowUserToAddRows = false;
                dataGridViewConsumables.ReadOnly = true;

                // Скрываем ID, чтобы не мешал
                if (dataGridViewConsumables.Columns["ID"] != null)
                {
                    dataGridViewConsumables.Columns["ID"].Visible = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки материалов: " + ex.Message);
            }    
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            LoadConsumables(txtSearch.Text.Trim());
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string name = Microsoft.VisualBasic.Interaction.InputBox("Введите название материала:", "Новый материал", "");
            if (string.IsNullOrEmpty(name)) return;

            string qtyStr = Microsoft.VisualBasic.Interaction.InputBox("Введите количество на складе:", "Новый материал", "0");
            if (!int.TryParse(qtyStr, out int qty)) return;

            string minQtyStr = Microsoft.VisualBasic.Interaction.InputBox("Введите минимальный запас:", "Новый материал", "5");
            if (!int.TryParse(minQtyStr, out int minQty)) return;

            try
            {
                using (MySqlConnection conn = DbConnection.GetConnection())
                {
                    conn.Open();
                    string sql = "INSERT INTO consumables (name, stock_qty, min_qty) VALUES (@name, @qty, @min)";
                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@name", name);
                        cmd.Parameters.AddWithValue("@qty", qty);
                        cmd.Parameters.AddWithValue("@min", minQty);
                        cmd.ExecuteNonQuery();
                    }
                }
                MessageBox.Show("Материал добавлен!");
                LoadConsumables();
            }
            catch (Exception ex) { MessageBox.Show("Ошибка: " + ex.Message); }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dataGridViewConsumables.CurrentRow == null)
            {
                MessageBox.Show("Выберите материал для редактирования!");
                return;
            }

            try
            {
                int id = Convert.ToInt32(dataGridViewConsumables.CurrentRow.Cells["ID"].Value);
                string currentName = dataGridViewConsumables.CurrentRow.Cells["Наименование"].Value.ToString();
                string currentQty = dataGridViewConsumables.CurrentRow.Cells["Остаток"].Value.ToString();

                // Спрашиваем новое количество
                string newQtyStr = Microsoft.VisualBasic.Interaction.InputBox($"Введите новый остаток для '{currentName}':", "Редактирование", currentQty);
                if (!int.TryParse(newQtyStr, out int newQty)) return;

                using (MySqlConnection conn = DbConnection.GetConnection())
                {
                    conn.Open();
                    string sql = "UPDATE consumables SET stock_qty = @qty WHERE id = @id";
                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@qty", newQty);
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.ExecuteNonQuery();
                    }
                }
                MessageBox.Show("Количество обновлено!");
                LoadConsumables();
            }
            catch (Exception ex) { MessageBox.Show("Ошибка редактирования: " + ex.Message); }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridViewConsumables.CurrentRow == null)
            {
                MessageBox.Show("Выберите материал для удаления!");
                return;
            }

            if (MessageBox.Show("Удалить материал?", "Подтверждение", MessageBoxButtons.YesNo) == DialogResult.No) return;

            try
            {
                int id = Convert.ToInt32(dataGridViewConsumables.CurrentRow.Cells["ID"].Value);
                using (MySqlConnection conn = DbConnection.GetConnection())
                {
                    conn.Open();
                    string sql = "DELETE FROM consumables WHERE id = @id";
                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.ExecuteNonQuery();
                    }
                }
                MessageBox.Show("Материал удален!");
                LoadConsumables();
            }
            catch (Exception ex) { MessageBox.Show("Ошибка удаления: " + ex.Message); }
        }
    }
}