using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace BookDealer.Pages.Profile
{
    public partial class EditProfileWindow : Window
    {
        public EditProfileWindow()
        {
            InitializeComponent();
            var user = Core.CurrentUser;
            if (user != null)
            {
                NameTb.Text = user.DisplayName;
                EmailTb.Text = user.Email;
                LoginTb.Text = user.Login;
            }
        }

        private void SaveBtn_Click(object sender, RoutedEventArgs e)
        {
            var user = Core.CurrentUser;
            if (user == null) return;

            string name = NameTb.Text.Trim();
            string email = EmailTb.Text.Trim();
            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(email))
            {
                MessageBox.Show("Заполните имя и электронную почту.");
                return;
            }

            try
            {
                if (Core.DB.Users.Any(u => u.UserID != user.UserID && u.Email == email))
                {
                    MessageBox.Show("Этот адрес электронной почты уже используется.");
                    return;
                }

                user.DisplayName = name;
                user.Email = email;
                Core.DB.SaveChanges();
                DialogResult = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось сохранить профиль: " + ex.GetBaseException().Message);
            }
        }

        private void CancelBtn_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }

        private void ThemeChangeBtn_Click(object sender, RoutedEventArgs e)
        {
            ThemeManager.SwitchTheme();
        }
    }
}
