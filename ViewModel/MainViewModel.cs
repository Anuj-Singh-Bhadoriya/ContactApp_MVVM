using ContactApp_WPF.Classes;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Data;
using System.Text;
using System.Windows;
using System.Windows.Data;
using System.Windows.Input;

namespace ContactApp_WPF.ViewModel
{
    public class MainViewModel : INotifyPropertyChanged
    {
        public ICommand TestCommand { get; }
        public ICommand AddContacts_Command { get; }
        public ICommand ShowContacts_Command { get; }
        public ICommand DeleteContact_command { get; }
        public ObservableCollection <ContactClass> ContactList { get; set; }
        private ContactClass _selectedcontact;
        public ContactClass SelectedContact
        {
            get { return _selectedcontact; }
            set
            {
                _selectedcontact = value;
                OnPropertyChanged(nameof(SelectedContact));
            }
        }
        private ICollectionView _contactview;
        public ICollectionView ContactView
        {
            get { return _contactview; }
            set
            {
                _contactview = value;
                OnPropertyChanged(nameof(ContactView));
            }
        }
        private string _searchtext;
        public string SearchText
        {
            get { return _searchtext; }
            set
            {
                _searchtext = value; OnPropertyChanged(nameof(SearchText));
                ContactView?.Refresh();
            }
        }
       

        public MainViewModel()
        {

            TestCommand = new RelayCommand(() =>
            {
                MessageBox.Show("Working!");
            });
            ContactList = new ObservableCollection<ContactClass>()
            {
                new ContactClass { FullName = "Anuj", Email = "anuj@gmail.com", PhoneNumber = "1234567890" },
                new ContactClass { FullName = "Rahul", Email = "rahul@gmail.com", PhoneNumber = "9876543210" },
                new ContactClass { FullName = "Aman", Email = "aman@gmail.com", PhoneNumber = "9876543210" },
                new ContactClass { FullName = "Pradeep", Email = "pradeep@gmail.com", PhoneNumber = "9876543210" },
                new ContactClass { FullName = "kamlesh", Email = "kamlesh@gmail.com", PhoneNumber = "9876543210" },
                new ContactClass { FullName = "manish", Email = "manish@gmail.com", PhoneNumber = "9876543210" },
                new ContactClass { FullName = "Veer", Email = "Veer@gmail.com", PhoneNumber = "9876543210" },
                new ContactClass { FullName = "Priya", Email = "priya@gmail.com", PhoneNumber = "5556667777" }
            };

            ContactView = CollectionViewSource.GetDefaultView(ContactList);
            ContactView.Filter = FilterContacts;

            AddContacts_Command = new RelayCommand(AddContacts);
            ShowContacts_Command = new RelayCommand(ShowContacts);
            DeleteContact_command = new RelayCommand(DeleteContacts);
        }
        private bool FilterContacts(object obj)
        {
            if (obj is ContactClass contact)
            {
                if (string.IsNullOrWhiteSpace(SearchText))
                    return true;

                return contact.FullName.ToLower()
                    .Contains(SearchText.ToLower());
            }
            return false;
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string propertyName) 
        => PropertyChanged?.Invoke(this,  new PropertyChangedEventArgs(propertyName));

        private void AddContacts()
        {
            NewContact newcontactWindow = new NewContact();
            if (newcontactWindow.ShowDialog() == true)
            {
                ContactList.Add(newcontactWindow.newContactdata);
                MessageBox.Show("Add New Contact Successfully ");
            }

        }
        private void DeleteContacts()
        {
            ContactList.Remove(SelectedContact);
        }
        private void ShowContacts()
        {
          // ContactPanel.Visibility = Visibility.Visible;
        }



    }
}
