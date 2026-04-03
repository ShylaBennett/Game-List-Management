using Microsoft.Extensions.Configuration;
using System.Configuration;
using System.Data;
using System.Windows;

namespace FinalProject
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        internal static IConfiguration JsonConfig { get; private set; }

        private void Application_Startup(object sender, StartupEventArgs e)
        {
            JsonConfig = new ConfigurationBuilder()
                .AddJsonFile("appsettings.json")
                .Build();

            MainWindow mainWin = new MainWindow();
            mainWin.Show();


        }
    }

}
