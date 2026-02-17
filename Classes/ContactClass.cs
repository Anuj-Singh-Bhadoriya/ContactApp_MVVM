using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Data.Sqlite;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel;

namespace ContactApp_WPF.Classes
{
    public class ContactClass : INotifyPropertyChanged
    {
        private string _fullname;
        private string _email;
        private string _phonenumber;

        [Key]
        public int Id { get; set; }

       

        public string FullName
        { 
            get => _fullname;
            set { _fullname = value; OnPropertyChanged(nameof(FullName)); }
        }

        public string Email
        { 
            get=>_email;
            set { _email = value; OnPropertyChanged(nameof(Email)); }
        }

        public String PhoneNumber
        { 
            get=>_phonenumber;
            set { _phonenumber = value; OnPropertyChanged(nameof(PhoneNumber)); }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string propertyName)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
