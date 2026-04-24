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
using System.Xml.Linq;
using Cooking.Model;
using EasyCaptcha.Wpf;
using GroupWork.db_service;
using GroupWork.domain;
using GroupWork.models;

namespace GroupWork.views.windows
{
    public partial class RegistrationWindow : Window
    {
        UserDb userDb = new UserDb();
        ValidationUtil validationUtil = new ValidationUtil();
        public RegistrationWindow()
        {
            InitializeComponent();
            generateCaptcha();
        }

        private void registerBtn(object sender, RoutedEventArgs e)
        {
            string surname = surnameField.Text.Trim();
            string login = loginField.Text.Trim();
            string name = nameField.Text.Trim();
            string phone = phoneField.Text.Trim();
            string password = passwordField.Password;
            string repeatedPswd= repeatPasswordField.Password;

            if (!validationUtil.isFilled(surname,login,name,phone,password, repeatedPswd))
            {
                error.Text = "Заполните все поля!";
                return;
            }

            if(password != repeatedPswd)
            {
                error.Text = "Пароли не совпадают!";
                return;
            }

            User newUser = new User(login, password, lastName: surname, name: name, phone: phone, role:3);
            if (userDb.AddUser(newUser))
            {
                CurrentUser.currentUser = newUser;
                MainWindow window = new MainWindow();
                window.Show();
                this.Close();
            }
         
        }

        private void loginBtn(object sender, RoutedEventArgs e)
        {
            LoginWindow window = new LoginWindow();
            window.Show();
            this.Close();
        }



        private void changeCaptchaBtn(object sender, RoutedEventArgs e)
        {
            generateCaptcha();
        }

        private void generateCaptcha()
        {
        
        }
    }
}
