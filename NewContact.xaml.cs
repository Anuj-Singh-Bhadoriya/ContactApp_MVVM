using ContactApp_WPF.Classes;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Security.Policy;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using ContactApp_WPF.Classes;


namespace ContactApp_WPF
{
    /// <summary>
    /// Interaction logic for NewContact.xaml
    /// </summary>
    public partial class NewContact : Window
    {
       public ContactClass newContactdata { get; set; }
      

        public NewContact()
        {
            InitializeComponent();

            newContactdata = new ContactClass();
            DataContext = newContactdata;
            // Center window relative to owner
            this.WindowStartupLocation = WindowStartupLocation.CenterOwner;
        }
        private void add_newcontact(object sender, RoutedEventArgs e)
        {
           
            DialogResult = true; // closes window

        }


    }
}
