using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using GroupWork.domain;
using System.Xml.Linq;
using GroupWork.models;
using EasyCaptcha.Wpf;
using GroupWork.views.dialogs;
using Cooking.Model;
using GroupWork.db_service;

namespace GroupWork.views.windows
{
    public partial class LoginWindow : Window
    {
        UserDb userDb = new UserDb();
        ValidationUtil validationUtil = new ValidationUtil();
        bool isBlocked = false;
        public LoginWindow()
        {
            InitializeComponent();
        }

        private void registerBtn(object sender, RoutedEventArgs e)
        {
            RegistrationWindow registrationWindow = new RegistrationWindow();
            registrationWindow.Show();
            this.Close();
        }

        private void loginBtn(object sender, RoutedEventArgs e)
        {       

            string login = loginField.Text.Trim();
            string password = passwordField.Password;

            if (!validationUtil.isFilled(login, password))
            {
                error.Text = "Заполните все поля!";
                return;
            }

            User? validUser = userDb.LoadUser(login);
            if (validUser == null)
            {
                error.Text = "Неверный логин или пароль!";
                return;
            }

            if(validUser.Password != password)
            {
                error.Text = "Неверный логин или пароль!";
                return;
            }

            CurrentUser.currentUser = validUser;
            MainWindow window = new MainWindow();
            window.Show();
            this.Close();
        }

        private void updateEnabledState()
        {
            btnAuth.IsEnabled = !isBlocked;
        }
    }
}
