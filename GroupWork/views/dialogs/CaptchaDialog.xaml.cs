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
using EasyCaptcha.Wpf;

namespace GroupWork.views.dialogs
{
    /// <summary>
    /// Логика взаимодействия для CaptchaDialog.xaml
    /// </summary>
    public partial class CaptchaDialog : Window
    {
        public CaptchaDialog()
        {
            InitializeComponent();
            generateCaptcha();
        }

        private void captchaBtn(object sender, RoutedEventArgs e)
        {
            if(captchaField.Text == MyCaptcha.CaptchaText)
            {
                this.Close();
            }
        }

        private void changeCaptchaBtn(object sender, RoutedEventArgs e)
        {
            generateCaptcha();
        }

        private void generateCaptcha()
        {
            MyCaptcha.CreateCaptcha(Captcha.LetterOption.Alphanumeric, 5);
        }
    }
}
