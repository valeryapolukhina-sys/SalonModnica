using MySql.Data.MySqlClient;
using System;
using System.Windows.Forms;

namespace SalonModnica
{
    public partial class RegisterForm : Form
    {
        public RegisterForm()
        {
            InitializeComponent();
            // При открытии формы сразу загружаем список ролей в выпадающий список
            LoadRoles();
        }

        private void LoadRoles()
        {
            try
            {
                // Запрашиваем роли из БД (Администратор, Мастер, Управляющий)
                // Гостя (id=4) исключаем, чтобы не регистрировали его вручную
                var dt = DbConnection.ExecuteSelect(
                    "SELECT id, name FROM roles WHERE id IN (1,2,3,4) ORDER BY id");

                cmbRole.DataSource = dt;
                cmbRole.DisplayMember = "name"; // Показываем название роли
                cmbRole.ValueMember = "id";     // А внутри храним её id
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось загрузить роли: " + ex.Message);
            }
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            lblInfo.Visible = false; // Скрываем старые ошибки

            string login = txtLogin.Text.Trim();
            string password = txtPassword.Text;
            string confirm = txtConfirm.Text;
            string fullName = txtFullName.Text.Trim();

            // Валидация (проверка) введенных данных
            if (string.IsNullOrWhiteSpace(login) || login.Length < 3)
            {
                ShowInfo("Логин должен содержать минимум 3 символа.");
                return;
            }
            if (string.IsNullOrEmpty(password) || password.Length < 6)
            {
                ShowInfo("Пароль должен содержать минимум 6 символов.");
                return;
            }
            if (password != confirm)
            {
                ShowInfo("Пароли не совпадают.");
                return;
            }
            if (string.IsNullOrWhiteSpace(fullName))
            {
                ShowInfo("Укажите ФИО.");
                return;
            }
            if (cmbRole.SelectedValue == null)
            {
                ShowInfo("Выберите роль.");
                return;
            }

            try
            {
                // Хешируем пароль (создаем соль и хеш)
                string saltBase64 = SecurityHelper.GenerateSalt();
                string hashBase64 = SecurityHelper.HashPassword(password, saltBase64);
                const string query = @"
                    INSERT INTO users (login, password_hash, salt, role_id, full_name, is_active)
                    VALUES (@login, @hash, @salt, 4, @fullName, 1)";

                // Выполняем запрос с параметрами
                int rows = DbConnection.ExecuteNonQuery(query,
                    new MySqlParameter("@login", login),
                    new MySqlParameter("@hash", hashBase64),
                    new MySqlParameter("@salt", saltBase64),
                    new MySqlParameter("@fullName", fullName));

                if (rows > 0)
                {
                    // Если зарегистрировали клиента (roleId == 4), создаем ему карточку в таблице clients
                    if ((int)cmbRole.SelectedValue == 4)
                    {
                        // Разбиваем введенное ФИО на фамилию и имя (по пробелу)
                        string[] nameParts = fullName.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                        string lastName = nameParts.Length > 0 ? nameParts[0] : "Неизвестно";
                        string firstName = nameParts.Length > 1 ? nameParts[1] : "Неизвестно";

                        string insertClientSql = "INSERT INTO clients (last_name, first_name, phone, email, bonus_balance) " +
                                                 "VALUES (@last, @first, 'Не указан', 'Не указан', 0)";

                        // Выполняем вставку в таблицу клиентов
                        DbConnection.ExecuteNonQuery(insertClientSql,
                            new MySqlParameter("@last", lastName),
                            new MySqlParameter("@first", firstName));
                    }

                    MessageBox.Show("Регистрация успешна. Войдите под своими данными.",
                        "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close(); // Закрываем форму регистрации
                }
            }
            catch (MySqlException ex) when (ex.Number == 1062) // Ошибка 1062 - дубликат уникального поля
            {
                ShowInfo("Пользователь с таким логином уже существует.");
            }
            catch (Exception ex)
            {
                ShowInfo("Ошибка регистрации: " + ex.Message);
            }
        }

        // Вспомогательный метод для показа ошибок красным текстом
        private void ShowInfo(string message)
        {
            lblInfo.Text = message;
            lblInfo.Visible = true;
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void RegisterForm_Load(object sender, EventArgs e)
        {

        }
    }
}