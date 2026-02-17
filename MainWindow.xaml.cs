using ContactApp_WPF.Classes;


using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace ContactApp_WPF
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window,INotifyPropertyChanged
    {
        public ObservableCollection<ContactClass> ContactList { get; set; }
        private ContactClass _selectedContact;
        public ContactClass SelectedContact
        {
            get => _selectedContact;
            set
            {
                _selectedContact = value;
                OnPropertyChanged(nameof(SelectedContact));
            }
        }

        public MainWindow()
        {
            InitializeComponent();
            ContactList = new ObservableCollection<ContactClass>()
            {
                  new ContactClass { FullName = "Anuj", Email = "anuj@gmail.com", PhoneNumber = "1234567890" },
                  new ContactClass { FullName = "Rahul", Email = "rahul@gmail.com", PhoneNumber = "9876543210" },
                  new ContactClass { FullName = "Priya", Email = "priya@gmail.com", PhoneNumber = "5556667777" }
            };
            DataContext = this;
        }
        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string propertyName)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

      
        private void ContactMenuItem_Click(object sender, RoutedEventArgs e)
        {
            NewContact newcontactWindow = new NewContact();
            if(newcontactWindow.ShowDialog() == true)
            {
                ContactList.Add(newcontactWindow.newContactdata);
                MessageBox.Show("Add New Contact Successfully ");
            }
            
        }
        private void ShowContacts_Click(object sender, RoutedEventArgs e)
        {
            ContactPanel.Visibility = Visibility.Visible;
        }

       


    }
}