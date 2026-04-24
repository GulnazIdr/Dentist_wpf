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
using System.Windows.Navigation;
using System.Windows.Shapes;
using Cooking.Model;
using GroupWork.models;

namespace GroupWork.views.pages
{
    public partial class ProfilePage : Page
    {
        public ProfilePage()
        {
            InitializeComponent();
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            if (CurrentUser.currentUser != null) {
                User user = CurrentUser.currentUser;
                surnameField.Text = user.LastName;
                nameField.Text = user.Name;
                loginField.Text = user.Login;
                phoneField.Text = user.Phone;
                    }
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            CurrentUser.currentUser.LastName = surnameField.Text;
            CurrentUser.currentUser.Name = nameField.Text;
            CurrentUser.currentUser.Phone = phoneField.Text;
            CurrentUser.currentUser.Login = loginField.Text;
        }
    }
}
