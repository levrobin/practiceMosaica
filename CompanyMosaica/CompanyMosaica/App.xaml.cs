using System.Windows;

namespace CompanyMosaica
{
    public partial class App : Application
    {
        public static UserInfo CurrentUser { get; set; }

        private void Application_Startup(object sender, StartupEventArgs e)
        {
            // Показываем окно входа при запуске
            LoginWindow loginWindow = new LoginWindow();
            loginWindow.Show();
        }
    }
}