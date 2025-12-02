using Microsoft.Data.SqlClient;
using System.Windows;

namespace CompanyMosaica
{
    public partial class LoginWindow : Window
    {

        private string connectionString = "Data Source=HUAWEI\\SQLEXPRESS;Initial Catalog=КомпанияМозаика;Integrated Security=True;TrustServerCertificate=true";
        private string password = "";

        public LoginWindow()
        {
            InitializeComponent();

            // состояние кнопки входа
            UpdateLoginButton();
        }

        private bool CanLogin()
        {
            return !string.IsNullOrWhiteSpace(txtUsername.Text) &&
                   !string.IsNullOrWhiteSpace(password);
        }

        public void UpdateLoginButton()
        {
            btnLogin.IsEnabled = CanLogin();
        }

        private void Login()
        {
            try
            {
                ClearError();

                // проверка пользователя в бд
                string query = @"
                    SELECT u.UserID, u.Username, u.Password, u.RoleName
                    FROM Users u
                    WHERE u.Username = @Username AND u.Password = @Password";

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@Username", txtUsername.Text);
                    command.Parameters.AddWithValue("@Password", password);

                    connection.Open();
                    SqlDataReader reader = command.ExecuteReader();

                    if (reader.Read())
                    {
                        int userId = reader.GetInt32(0);
                        string username = reader.GetString(1);
                        string userRoleName = reader.IsDBNull(3) ? "Пользователь" : reader.GetString(3);

                        // информация о пользователе
                        App.CurrentUser = new UserInfo
                        {
                            UserId = userId,
                            Username = username,
                            RoleName = userRoleName
                        };

                        MainWindow mainWindow = new MainWindow();
                        mainWindow.Show();

                        this.Close();
                    }
                    else
                    {
                        ShowError("Неверный логин или пароль");
                    }
                }
            }
            catch (Exception ex)
            {
                ShowError($"Ошибка при входе в систему: {ex.Message}");
            }
        }

        private void ShowError(string message)
        {
            txtError.Text = message;
            borderError.Visibility = Visibility.Visible;
            txtError.Visibility = Visibility.Visible;
        }

        private void ClearError()
        {
            txtError.Text = "";
            borderError.Visibility = Visibility.Collapsed;
            txtError.Visibility = Visibility.Collapsed;
        }

        private void txtUsername_KeyUp(object sender, System.Windows.Input.KeyEventArgs e)
        {
            UpdateLoginButton();
            ClearError();

            if (e.Key == System.Windows.Input.Key.Enter && CanLogin())
            {
                Login();
            }
        }

        private void txtPassword_PasswordChanged(object sender, RoutedEventArgs e)
        {
            password = txtPassword.Password;
            UpdateLoginButton();
            ClearError();
        }

        private void txtPassword_KeyUp(object sender, System.Windows.Input.KeyEventArgs e)
        {
            if (e.Key == System.Windows.Input.Key.Enter && CanLogin())
            {
                Login();
            }
        }

        public void btnLogin_Click(object sender, RoutedEventArgs e)
        {
            Login();
        }

        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }

    public class UserInfo
    {
        public int UserId { get; set; }
        public string Username { get; set; }
        public string RoleName { get; set; }
    }
}