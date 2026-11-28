using System;
using System.Windows.Forms;

namespace SalonModnica
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();

            // Настраиваем кнопки в зависимости от роли
            ApplyRolePermissions();

            // Показываем в углу, кто вошел в систему (если Label существует)
            if (lblUserInfo != null)
            {
                lblUserInfo.Text = $"Пользователь: {UserSession.FullName} ({UserSession.RoleName})";
            }
        }

        private void ApplyRolePermissions()
        {
            // БЕЗОПАСНАЯ НАСТРОЙКА: проверяем, существует ли кнопка (не равна ли она null)
            if (btnAppointments != null) btnAppointments.Visible = false;
            if (btnClients != null) btnClients.Visible = false;
            if (btnServices != null) btnServices.Visible = false;
            if (btnConsumables != null) btnConsumables.Visible = false;
            if (btnUsers != null) btnUsers.Visible = false;
            if (btnReports != null) btnReports.Visible = false;

            // Показываем нужные кнопки в зависимости от ID роли
            switch (UserSession.RoleId)
            {
                case 1: // Администратор
                    if (btnAppointments != null) btnAppointments.Visible = true;
                    if (btnClients != null) btnClients.Visible = true;
                    if (btnServices != null) btnServices.Visible = true;
                    if (btnConsumables != null) btnConsumables.Visible = true;
                    if (btnUsers != null) btnUsers.Visible = true;
                    if (btnReports != null) btnReports.Visible = true;
                    break;

                case 2: // Мастер
                    if (btnAppointments != null) btnAppointments.Visible = true;
                    if (btnConsumables != null) btnConsumables.Visible = true;
                    break;

                case 3: // Управляющий
                    if (btnServices != null) btnServices.Visible = true;
                    if (btnReports != null) btnReports.Visible = true;
                    if (btnUsers != null) btnUsers.Visible = true;
                    break;

                case 4: // Гость
                    if (btnServices != null) btnServices.Visible = true;
                    break;
            }
        }

        // Обработчик кнопки "Выйти"
        private void btnLogout_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Вы действительно хотите выйти?", "Выход", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                UserSession.Clear();
                this.Hide();
                var login = new LoginForm();
                login.Show();
            }
        }

        // Вспомогательный метод для открытия других форм ВНУТРИ панели
        private void OpenChildForm(Form child)
        {
            // Проверяем, существует ли панель. Если нет — открываем форму отдельно.
            if (panelContent != null)
            {
                panelContent.Controls.Clear();
                child.TopLevel = false;
                child.FormBorderStyle = FormBorderStyle.None;
                child.Dock = DockStyle.Fill;
                panelContent.Controls.Add(child);
                child.Show();
            }
            else
            {
                child.Show(); // Если панели нет, просто открываем окно
            }
        }

        // Обработчик кнопки "Записи"
        private void btnAppointments_Click(object sender, EventArgs e)
        {
            if (!UserSession.IsAdmin && !UserSession.IsMaster)
            {
                MessageBox.Show("Недостаточно прав для работы с записями.");
                return;
            }
            OpenChildForm(new AppointmentsForm());
        }

        // Обработчик кнопки "Пользователи"
        private void btnUsers_Click(object sender, EventArgs e)
        {
            if (!UserSession.IsAdmin)
            {
                MessageBox.Show("Только администратор может управлять пользователями.");
                return;
            }
            MessageBox.Show("Форма управления пользователями в разработке.");
        }

        private void btnClients_Click(object sender, EventArgs e)
        {
            {
                // Открываем форму клиентов
                // Если у вас есть панель panelContent (как в коде, который я давал ранее), 
                // то используем OpenChildForm, иначе просто Show().

                // Если у вас есть панель:
                OpenChildForm(new ClientsForm());

                // Если панели нет, используйте просто:
                // ClientsForm clientsForm = new ClientsForm();
                // clientsForm.ShowDialog();
            }
        }

        private void btnAppointments_Click_1(object sender, EventArgs e)
        {
            if (!UserSession.IsAdmin && !UserSession.IsMaster)
            {
                MessageBox.Show("Недостаточно прав для работы с записями.");
                return;
            }
            OpenChildForm(new AppointmentsForm());
        }

        private void btnServices_Click(object sender, EventArgs e)
        {
            OpenChildForm(new ServicesForm());
        }

        private void btnConsumables_Click(object sender, EventArgs e)
        {
            OpenChildForm(new ConsumablesForm());
        }

        private void btnUsers_Click_1(object sender, EventArgs e)
        {
            if (!UserSession.IsAdmin)
            {
                MessageBox.Show("Только администратор может управлять пользователями.");
                return;
            }
            OpenChildForm(new UsersForm());
        }
    }
}