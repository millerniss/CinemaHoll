using System;
using System.Windows.Forms;

namespace cinema
{
    public partial class LoginForm : Form
    {
        // Если форма авторизации открыта из MainForm,
        // сохраняем ссылку на уже существующую главную форму.
        private MainForm existingMainForm;

        public LoginForm()
        {
            InitializeComponent();

            txtPassword.UseSystemPasswordChar = true;

            btnLogin.Click += btnLogin_Click;
            btnForgotPassword.Click += btnForgotPassword_Click;
        }

        // Конструктор для повторной авторизации без потери данных.
        public LoginForm(MainForm mainForm) : this()
        {
            existingMainForm = mainForm;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string login = txtLogin.Text.Trim();
            string password = txtPassword.Text;

            if (login == "" || password == "")
            {
                MessageBox.Show(
                    "Введите логин и пароль!",
                    "Авторизация",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            string role;

            if (AuthService.Authenticate(login, password, out role))
            {
                MessageBox.Show(
                    "Добро пожаловать! Роль: " + role,
                    "Успешная авторизация",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                // Повторный вход: меняем роль у существующей формы.
                // Не создаём MainForm заново, поэтому данные сохраняются.
                if (existingMainForm != null)
                {
                    existingMainForm.ChangeUserRole(role);
                    existingMainForm.Show();
                    existingMainForm.Activate();
                    this.Close();
                    return;
                }

                // Первый вход после запуска программы.
                MainForm mainForm = new MainForm(role);
                mainForm.FormClosed += (s, args) => this.Close();

                this.Hide();
                mainForm.Show();
            }
            else
            {
                MessageBox.Show(
                    "Неверный логин или пароль!",
                    "Ошибка авторизации",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                txtPassword.Clear();
                txtPassword.Focus();
            }
        }

        private void btnForgotPassword_Click(object sender, EventArgs e)
        {
            using (RecoveryForm recoveryForm = new RecoveryForm())
            {
                recoveryForm.ShowDialog(this);
            }
        }

        // Оставлено для совместимости с уже существующей кнопкой,
        // если она размещена на форме в Designer.
        private void button1_Click(object sender, EventArgs e)
        {
            if (existingMainForm != null)
            {
                existingMainForm.ChangeUserRole("Зритель");
                existingMainForm.Show();
                existingMainForm.Activate();
                this.Close();
                return;
            }

            MainForm mainForm = new MainForm("Зритель");
            mainForm.FormClosed += (s, args) => this.Close();
            this.Hide();
            mainForm.Show();
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
        }
    }
}