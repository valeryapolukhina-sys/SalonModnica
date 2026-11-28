using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace SalonModnica
{
    public partial class ClientsForm : Form
    {
        public ClientsForm()
        {
            InitializeComponent();
        }

        private void ClientsForm_Load(object sender, EventArgs e)
        {
            LoadClients();
        }

        private void LoadClients(string searchText = "")
        {
            try
            {
                DataTable table = new DataTable();
                using (MySqlConnection conn = DbConnection.GetConnection())
                {
                    conn.Open();
                    string sql = "SELECT id AS 'ID', last_name AS 'Фамилия', first_name AS 'Имя', phone AS 'Телефон', email AS 'Email', bonus_balance AS 'Бонусы' FROM clients";

                    // Если ввели текст, ищем по фамилии, имени или телефону
                    if (!string.IsNullOrEmpty(searchText))
                    {
                        sql += " WHERE last_name LIKE @search OR first_name LIKE @search OR phone LIKE @search";
                    }

                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {
                        if (!string.IsNullOrEmpty(searchText))
                            cmd.Parameters.AddWithValue("@search", "%" + searchText + "%");

                        MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
                        adapter.Fill(table);
                    }
                }

                // =========================================================
                // ВОТ ЗДЕСЬ МЫ ДОБАВЛЯЕМ РАСШИФРОВКУ ТЕЛЕФОНОВ ПЕРЕД ВЫВОДОМ В ТАБЛИЦУ
                // =========================================================
                foreach (DataRow row in table.Rows)
                {
                    if (row["Телефон"] != DBNull.Value)
                    {
                        string encrypted = row["Телефон"].ToString();
                        row["Телефон"] = CaesarCipher.Decrypt(encrypted);
                    }
                }
                // =========================================================

                dataGridViewClients.DataSource = table;
                dataGridViewClients.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dataGridViewClients.AllowUserToAddRows = false;
                dataGridViewClients.ReadOnly = true;
                if (dataGridViewClients.Columns["ID"] != null)
                {
                    dataGridViewClients.Columns["ID"].Visible = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки клиентов: " + ex.Message);
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            LoadClients(txtSearch.Text.Trim());
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string lastName = Microsoft.VisualBasic.Interaction.InputBox("Введите фамилию:", "Новый клиент", "");
            if (string.IsNullOrEmpty(lastName)) return;

            string firstName = Microsoft.VisualBasic.Interaction.InputBox("Введите имя:", "Новый клиент", "");
            if (string.IsNullOrEmpty(firstName)) return;

            string phone = Microsoft.VisualBasic.Interaction.InputBox("Введите телефон (только цифры и +):", "Новый клиент", "+7");
            if (string.IsNullOrEmpty(phone)) return;

            // --- ПРОВЕРКА ТЕЛЕФОНА ---
            if (!System.Text.RegularExpressions.Regex.IsMatch(phone, @"^\+?[0-9]{10,15}$"))
            {
                MessageBox.Show("Ошибка! Телефон должен содержать только цифры (и знак + в начале).\nПример: +79001112233", "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string email = Microsoft.VisualBasic.Interaction.InputBox("Введите Email:", "Новый клиент", "@");
            if (string.IsNullOrEmpty(email)) return;

            // --- ПРОВЕРКА EMAIL ---
            if (!System.Text.RegularExpressions.Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                MessageBox.Show("Ошибка! Введите корректный Email.\nПример: ivan@mail.ru", "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                using (MySqlConnection conn = DbConnection.GetConnection())
                {
                    conn.Open();
                    // Теперь мы добавляем и email тоже!
                    string sql = "INSERT INTO clients (last_name, first_name, phone, email, bonus_balance) VALUES (@ln, @fn, @ph, @em, 0)";

                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@ln", lastName);
                        cmd.Parameters.AddWithValue("@fn", firstName);
                        string encryptedPhone = CaesarCipher.Encrypt(phone);
                        cmd.Parameters.AddWithValue("@ph", encryptedPhone);
                        cmd.Parameters.AddWithValue("@em", email);
                        cmd.ExecuteNonQuery();
                    }
                }
                MessageBox.Show("Клиент добавлен!");
                LoadClients(); // обновляем таблицу
            }
            catch (Exception ex) { MessageBox.Show("Ошибка: " + ex.Message); }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridViewClients.CurrentRow == null) return;

            if (MessageBox.Show("Удалить клиента?", "Подтверждение", MessageBoxButtons.YesNo) == DialogResult.No) return;

            try
            {
                int id = Convert.ToInt32(dataGridViewClients.CurrentRow.Cells["ID"].Value); // Убедитесь, что колонка называется ID!
                using (MySqlConnection conn = DbConnection.GetConnection())
                {
                    conn.Open();
                    string sql = "DELETE FROM clients WHERE id = @id";
                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.ExecuteNonQuery();
                    }
                }
                MessageBox.Show("Клиент удален!");
                LoadClients();
            }
            catch (Exception ex) { MessageBox.Show("Ошибка: " + ex.Message); }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dataGridViewClients.CurrentRow == null)
            {
                MessageBox.Show("Выберите клиента для редактирования!");
                return;
            }

            try
            {
                // 1. Получаем ID выбранного клиента
                int id = Convert.ToInt32(dataGridViewClients.CurrentRow.Cells["ID"].Value);

                // 2. Берем текущие данные из таблицы
                string currentLastName = dataGridViewClients.CurrentRow.Cells["Фамилия"].Value.ToString();
                string currentFirstName = dataGridViewClients.CurrentRow.Cells["Имя"].Value.ToString();

                // ВОТ ЗДЕСЬ МЫ РАСШИФРОВЫВАЕМ ТЕЛЕФОН, чтобы показать его пользователю в нормальном виде
                string encryptedPhone = dataGridViewClients.CurrentRow.Cells["Телефон"].Value.ToString();
                string currentPhone = CaesarCipher.Decrypt(encryptedPhone);

                // 3. Спрашиваем новые данные (используем InputBox)
                string newLastName = Microsoft.VisualBasic.Interaction.InputBox("Введите новую фамилию:", "Редактирование", currentLastName);
                if (string.IsNullOrEmpty(newLastName)) return;

                string newFirstName = Microsoft.VisualBasic.Interaction.InputBox("Введите новое имя:", "Редактирование", currentFirstName);
                if (string.IsNullOrEmpty(newFirstName)) return;

                // Спрашиваем новый телефон (по умолчанию показываем расшифрованный)
                string newPhone = Microsoft.VisualBasic.Interaction.InputBox("Введите новый телефон:", "Редактирование", currentPhone);
                if (string.IsNullOrEmpty(newPhone)) return;

                // 4. Обновляем данные в базе
                using (MySqlConnection conn = DbConnection.GetConnection())
                {
                    conn.Open();
                    string sql = "UPDATE clients SET last_name = @last, first_name = @first, phone = @phone WHERE id = @id";

                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@last", newLastName);
                        cmd.Parameters.AddWithValue("@first", newFirstName);

                        // А ЗДЕСЬ МЫ СНОВА ШИФРУЕМ ТЕЛЕФОН ПЕРЕД СОХРАНЕНИЕМ В БАЗУ
                        string newEncryptedPhone = CaesarCipher.Encrypt(newPhone);
                        cmd.Parameters.AddWithValue("@phone", newEncryptedPhone);

                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Данные клиента обновлены!");
                LoadClients(); // Обновляем таблицу на экране
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка редактирования: " + ex.Message);
            }
        }

        private void dataGridViewClients_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}