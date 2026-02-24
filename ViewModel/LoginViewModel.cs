using ContactApp_WPF.Model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using System.Windows;
using System.Windows.Input;

namespace ContactApp_WPF.ViewModel
{
    class LoginViewModel : INotifyPropertyChanged
    {
        private LoginModel _user;
        

        public ICommand LoginCommand { get; }

        public LoginViewModel()
        {
            _user = new LoginModel();
            LoginCommand = new RelayCommand<String>(Login);
        }

        public string Username
        {
            get => _user.username;
            set
            {
                _user.username = value;
                OnPropertyChanged(nameof(Username));
               
            }
        }

        public string Password
        {
            get => _user.password;
            set
            {
                _user.password = value;
                OnPropertyChanged(nameof(Password));
              
            }
        }

        public event Action LoginSucceeded;

        private void Login(String password)
        {

            Password = password;
            if (Username == "Admin" && Password == "Admin")
            {
                LoginSucceeded?.Invoke();
            }
            else
            {
                MessageBox.Show("Invalid Credentials");
            }
        }

        private bool CanLogin()
        {
            return !string.IsNullOrWhiteSpace(Username)
                   && !string.IsNullOrWhiteSpace(Password);
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged(string name)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}
