using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using ContactApp_WPF.ViewModel;

namespace ContactApp_WPF.View
{
    /// <summary>
    /// Interaction logic for LoginPage.xaml
    /// </summary>
    public partial class LoginPage : Window
    {
        public LoginPage()
        {
            InitializeComponent();
            var vm = new LoginViewModel();
            DataContext = vm;

            vm.LoginSucceeded += OnLoginSucceeded;
          
        }
      
        private void OnLoginSucceeded()
        {
            var main = new MainWindow();
            main.Show();
            this.Close();
        }
        private void Login_Click(object sender, RoutedEventArgs e)
        {
            var vm = (LoginViewModel)DataContext;
            vm.LoginCommand.Execute(txtPassword.Password);
        }
    }
}
