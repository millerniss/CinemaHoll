using System;
using System.Windows.Forms;

namespace cinema
{
    public partial class RecoveryForm : Form
    {
        public RecoveryForm()
        {
            InitializeComponent();

            txtNewPassword.UseSystemPasswordChar = true;
            txtConfirmPassword.UseSystemPasswordChar = true;

            btnSavePassword.Click += btnSavePassword_Click;
            btnBack.Click += btnBack_Click;
        }

        private void btnSavePassword_Click(
            object sender, EventArgs e)
        {
            string login = txtRecoveryLogin.Text.Trim();
            string newPassword = txtNewPassword.Text;
            string confirmPassword = txtConfirmPassword.Text;

            if (login == "" || newPassword == "" ||
                confirmPassword == "")
            {
                MessageBox.Show("Заполните все поля!");
                return;
            }

            if (newPassword.Length < 5)
            {
                MessageBox.Show(
                    "Пароль должен содержать не менее 5 символов!");
                return;
            }

            if (newPassword != confirmPassword)
            {
                MessageBox.Show("Пароли не совпадают!");
                return;
            }

            if (AuthService.ResetPassword(login, newPassword))
            {
                MessageBox.Show(
                    "Пароль успешно изменён!",
                    "Восстановление пароля",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                this.Close();
            }
            else
            {
                MessageBox.Show("Пользователь не найден!");
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}