using System;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace SalonModnica
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();

            // Проверяем подключение при запуске
            if (!DbConnection.TestConnection())
            {
                MessageBox.Show("Внимание! Нет подключения к базе данных.\nПроверьте, запущен ли MySQL и верен ли пароль в классе DbConnection.",
                                "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string login = txtLogin.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Введите логин и пароль!");
                return;
            }

            try
            {
                using (MySqlConnection conn = DbConnection.GetConnection())
                {
                    conn.Open();

                    // Получаем данные пользователя, включая его соль и хэш
                    string sql = @"SELECT u.id, u.full_name, r.name as role_name, u.password_hash, u.salt 
                                   FROM users u 
                                   JOIN roles r ON u.role_id = r.id 
                                   WHERE u.login = @login AND u.is_active = 1";

                    using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@login", login);

                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                string dbHash = reader["password_hash"].ToString();
                                string salt = reader["salt"].ToString();
                                int userId = Convert.ToInt32(reader["id"]);
                                string fullName = reader["full_name"].ToString();
                                string role = reader["role_name"].ToString();

                                reader.Close(); // Закрываем чтение

                                // Генерируем хэш из того пароля, который ввел пользователь
                                string inputHash = SecurityHelper.HashPassword(password, salt);

                                // Сравниваем хэши
                                bool isPasswordCorrect = (dbHash == inputHash);

                                if (isPasswordCorrect)
                                {
                                    // СОХРАНЯЕМ ДАННЫЕ В СЕССИЮ
                                    UserSession.UserId = userId;
                                    UserSession.FullName = fullName;
                                    UserSession.RoleName = role;

                                    // Определяем RoleId по названию роли (для разграничения прав)
                                    if (role == "Администратор") UserSession.RoleId = 1;
                                    else if (role == "Мастер") UserSession.RoleId = 2;
                                    else if (role == "Управляющий") UserSession.RoleId = 3;
                                    else UserSession.RoleId = 4; // Клиент / Гость

                                    // --- ЛОГИКА РАЗДЕЛЕНИЯ ФОРМ ---
                                    if (UserSession.RoleId == 4)
                                    {
                                        // Если это Клиент, открываем его личный кабинет
                                        ClientForm clientForm = new ClientForm();
                                        clientForm.Show();
                                    }
                                    else
                                    {
                                        // Для Администратора, Мастера и Управляющего открываем MainForm
                                        MainForm mainForm = new MainForm();
                                        mainForm.Show();
                                    }

                                    this.Hide(); // Прячем форму логина
                                }
                                else
                                {
                                    MessageBox.Show("Неверный пароль!");
                                }
                            }
                            else
                            {
                                MessageBox.Show("Пользователь не найден или заблокирован!");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка подключения к БД: " + ex.Message);
            }
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            // Открываем форму регистрации
            RegisterForm regForm = new RegisterForm();
            regForm.Show();

            // Скрываем форму логина
            this.Hide();
        }

        private void btnTogglePassword_Click(object sender, EventArgs e)
        {
            // Если пароль скрыт звездочками
            if (txtPassword.UseSystemPasswordChar == true)
            {
                // Показываем текст
                txtPassword.UseSystemPasswordChar = false;
                txtPassword.PasswordChar = '\0'; // Сбрасываем звездочку
                btnTogglePassword.Text = "🙈";
            }
            else
            {
                // Прячем текст
                txtPassword.UseSystemPasswordChar = true;
                btnTogglePassword.Text = "👁";
            }
        }

        private void txtPassword_DoubleClick(object sender, EventArgs e)
        {
            if (txtPassword.PasswordChar == '*')
            {
                txtPassword.PasswordChar = '\0';
            }
            else
            {
                txtPassword.PasswordChar = '*';
            }
        }
    }
}