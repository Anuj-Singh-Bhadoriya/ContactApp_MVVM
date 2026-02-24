using ContactApp_WPF.View;
using System.Configuration;
using System.Data;
using System.Windows;

namespace ContactApp_WPF
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            var login = new LoginPage();
            login.Show();
        }
    }

}
