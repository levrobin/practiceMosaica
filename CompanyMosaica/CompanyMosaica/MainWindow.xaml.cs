using Microsoft.Data.SqlClient;
using System.Data;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace CompanyMosaica
{
    public partial class MainWindow : Window
    {
        private string connectionString = "Data Source=HUAWEI\\SQLEXPRESS;Initial Catalog=КомпанияМозаика;Integrated Security=True;TrustServerCertificate=true";
        private string currentTable = "partners";
        private List<MaterialInfo> materialsList = new List<MaterialInfo>();

        public MainWindow()
        {
            InitializeComponent();

            // проверка авторизации
            if (App.CurrentUser == null)
            {
                MessageBox.Show("Доступ запрещен. Пожалуйста, войдите в систему.");
                this.Close();
                return;
            }

            txtCurrentUser.Text = App.CurrentUser.Username;
            txtUserRole.Text = $"Роль: {App.CurrentUser.RoleName}";

            // настройка прав доступа
            SetupAccessByRole();
            LoadData();
            SetActiveNavigation(navPartners);
        }

        private void SetupAccessByRole()
        {
            // настройка прав
            switch (App.CurrentUser.RoleName)
            {
                case "Сотрудник склада":
                    navOrders.Visibility = Visibility.Collapsed;
                    navProducts.Visibility = Visibility.Collapsed;
                    navEmployees.Visibility = Visibility.Collapsed;
                    navSuppliers.Visibility = Visibility.Collapsed;

                    btnProductionCalc.Visibility = Visibility.Collapsed;
                    btnMaterialAccounting.Visibility = Visibility.Visible;
                    btnEdit.IsEnabled = false;
                    btnDelete.IsEnabled = false;
                    break;

                case "Мастер производства":
                    navPartners.Visibility = Visibility.Collapsed;
                    navOrders.Visibility = Visibility.Collapsed;
                    navEmployees.Visibility = Visibility.Collapsed;

                    btnAdd.Visibility = Visibility.Collapsed;
                    btnDelete.Visibility = Visibility.Collapsed;
                    btnMaterialAccounting.Visibility = Visibility.Visible;
                    btnProductionCalc.Visibility = Visibility.Visible;
                    break;

                case "Аналитик":
                    btnAdd.Visibility = Visibility.Collapsed;
                    btnEdit.Visibility = Visibility.Collapsed;
                    btnDelete.Visibility = Visibility.Collapsed;
                    btnProductionCalc.Visibility = Visibility.Visible;
                    btnMaterialAccounting.Visibility = Visibility.Visible;
                    dataGridViewDatabase.IsReadOnly = true;
                    break;

                case "Менеджер":
                    navMaterials.Visibility = Visibility.Collapsed;
                    navEmployees.Visibility = Visibility.Collapsed;
                    navSuppliers.Visibility = Visibility.Collapsed;
                    btnProductionCalc.Visibility = Visibility.Collapsed;
                    btnMaterialAccounting.Visibility = Visibility.Collapsed;
                    btnDelete.Visibility = Visibility.Collapsed;
                    break;
            }
        }

        private void SetActiveNavigation(Border activeNav)
        {
            ResetNavigationStyles();

            activeNav.Style = (Style)FindResource("ActiveNavPanelStyle");
            if (activeNav.Child is TextBlock textBlock)
            {
                textBlock.Style = (Style)FindResource("ActiveNavTextStyle");
            }
        }

        private void ResetNavigationStyles()
        {
            Border[] navPanels = { navPartners, navOrders, navProducts, navMaterials, navEmployees, navSuppliers };

            foreach (var nav in navPanels)
            {
                if (nav.Visibility == Visibility.Visible)
                {
                    nav.Style = (Style)FindResource("NavPanelStyle");
                    if (nav.Child is TextBlock textBlock)
                    {
                        textBlock.Style = (Style)FindResource("NavTextStyle");
                    }
                }
            }
        }

        // загрузка данных в таблицу
        private void LoadData()
        {
            try
            {
                string query = GetQueryForCurrentTable();

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    SqlDataAdapter adapter = new SqlDataAdapter(query, connection);
                    DataTable dataTable = new DataTable();
                    adapter.Fill(dataTable);
                    dataGridViewDatabase.ItemsSource = dataTable.DefaultView;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private string GetQueryForCurrentTable()
        {
            switch (currentTable)
            {
                case "partners": return "SELECT PartnerID, PartnerType, CompanyName, LegalAddress, INN, DirectorName, Phone, Email, Rating FROM partners";
                case "orders": return "SELECT OrderID, PartnerID, EmployeeID, OrderDate, Status, TotalAmount, PrepaymentAmount FROM orders";
                case "products": return "SELECT ProductID, Article, ProductName, ProductType, MinPartnerPrice, ProductionTime, CostPrice, WorkshopNumber FROM products";
                case "materials":
                    return @"SELECT m.MaterialID, m.MaterialName, m.MaterialType, s.SupplierName, m.SupplierID, 
                    m.PackageQuantity, m.UnitOfMeasure, m.Cost, 
                    m.QuantityInStock, m.MinQuantity 
                         FROM materials m 
                         LEFT JOIN suppliers s ON m.SupplierID = s.SupplierID";
                case "employees": return "SELECT EmployeeID, FullName, RoleID, BirthDate, PassportData, Phone, Email FROM employees";
                case "suppliers": return "SELECT SupplierID, SupplierName, INN, LegalAddress, ContactPerson, Phone, Email, Rating, StartDate FROM suppliers";
                default: return "SELECT PartnerID, PartnerType, CompanyName, LegalAddress, INN, DirectorName, Phone, Email, Rating FROM partners";
            }
        }

        // Обработчики навигации
        private void NavPartners_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            currentTable = "partners";
            LoadData();
            lblCurrentTable.Text = "Таблица: Партнеры";
            materialsInputPanel.Visibility = Visibility.Collapsed;
            SetActiveNavigation(navPartners);
        }

        private void NavOrders_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            currentTable = "orders";
            LoadData();
            lblCurrentTable.Text = "Таблица: Заявки";
            materialsInputPanel.Visibility = Visibility.Collapsed;
            SetActiveNavigation(navOrders);
        }

        private void NavProducts_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            currentTable = "products";
            LoadData();
            lblCurrentTable.Text = "Таблица: Продукция";
            materialsInputPanel.Visibility = Visibility.Collapsed;
            SetActiveNavigation(navProducts);
        }

        private void NavMaterials_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            currentTable = "materials";
            LoadData();
            LoadSuppliers();
            LoadMaterialsAccounting();
            lblCurrentTable.Text = "Таблица: Склад";
            materialsInputPanel.Visibility = Visibility.Visible;
            SetActiveNavigation(navMaterials);
        }
        private void NavEmployees_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            currentTable = "employees";
            LoadData();
            lblCurrentTable.Text = "Таблица: Сотрудники";
            materialsInputPanel.Visibility = Visibility.Collapsed;
            SetActiveNavigation(navEmployees);
        }

        private void NavSuppliers_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            currentTable = "suppliers";
            LoadData();
            lblCurrentTable.Text = "Таблица: Поставщики";
            materialsInputPanel.Visibility = Visibility.Collapsed;
            SetActiveNavigation(navSuppliers);
        }

        // Показать нужную панель ввода
        private void ButtonAdd_Click(object sender, RoutedEventArgs e)
        {
            ShowAddForm();
        }

        private void ButtonEdit_Click(object sender, RoutedEventArgs e)
        {
            ShowEditForm();
        }

        private void ShowAddForm()
        {
            try
            {
                var editWindow = new EditWindow(currentTable);
                if (editWindow.ShowDialog() == true)
                {
                    LoadData();
                    if (currentTable == "materials")
                    {
                        LoadMaterialsAccounting();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка открытия окна: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ShowEditForm()
        {
            if (dataGridViewDatabase.SelectedItem == null)
            {
                MessageBox.Show("Выберите запись для редактирования", "Информация",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            try
            {
                DataRowView selectedRow = (DataRowView)dataGridViewDatabase.SelectedItem;
                int id = Convert.ToInt32(selectedRow[0]);

                var editWindow = new EditWindow(currentTable, id);
                if (editWindow.ShowDialog() == true)
                {
                    LoadData();
                    if (currentTable == "materials")
                    {
                        LoadMaterialsAccounting();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка открытия формы: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        public void ButtonDelete_Click(object sender, RoutedEventArgs e)
        {
            if (dataGridViewDatabase.SelectedItem == null)
            {
                MessageBox.Show("Выберите запись для удаления");
                return;
            }

            MessageBoxResult result = MessageBox.Show("Удалить выбранную запись?", "Подтверждение",
                MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    DataRowView selectedRow = (DataRowView)dataGridViewDatabase.SelectedItem;
                    int id = Convert.ToInt32(selectedRow[0]);

                    string query = $"DELETE FROM {currentTable} WHERE {GetIdColumnName()} = @ID";

                    using (SqlConnection connection = new SqlConnection(connectionString))
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@ID", id);
                        connection.Open();
                        command.ExecuteNonQuery();
                    }

                    LoadData();

                    if (currentTable == "materials")
                    {
                        LoadMaterialsAccounting();
                    }

                    MessageBox.Show("Запись успешно удалена");
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка удаления: {ex.Message}");
                }
            }
        }

        // загрузка и отображение материалов
        private void LoadMaterialsAccounting()
        {
            try
            {
                materialsList.Clear();
                string query = @"
                        SELECT m.MaterialID, m.MaterialName, m.MaterialType, m.SupplierID, 
                                m.PackageQuantity, m.UnitOfMeasure, m.Cost, m.QuantityInStock, 
                                m.MinQuantity, s.SupplierName, s.Rating, s.StartDate
                        FROM materials m 
                        LEFT JOIN suppliers s ON m.SupplierID = s.SupplierID
                        ORDER BY m.MaterialName";

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    SqlCommand command = new SqlCommand(query, connection);
                    connection.Open();
                    SqlDataReader reader = command.ExecuteReader();

                    while (reader.Read())
                    {
                        var material = new MaterialInfo
                        {
                            MaterialID = reader.GetInt32(0),
                            MaterialName = reader["MaterialName"]?.ToString() ?? "",
                            MaterialType = reader["MaterialType"]?.ToString() ?? "",
                            PackageQuantity = reader.IsDBNull(4) ? 0 : reader.GetDecimal(4),
                            UnitOfMeasure = reader["UnitOfMeasure"]?.ToString() ?? "",
                            Cost = reader.IsDBNull(6) ? 0 : reader.GetDecimal(6),
                            QuantityInStock = reader.IsDBNull(7) ? 0 : reader.GetDecimal(7),
                            MinQuantity = reader.IsDBNull(8) ? 0 : reader.GetDecimal(8),
                            SupplierName = reader["SupplierName"]?.ToString() ?? ""
                        };

                        materialsList.Add(material);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки материалов: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // расчет продукции
        private void BtnProductionCalc_Click(object sender, RoutedEventArgs e)
        {
            var calcWindow = new CalculationWindow();
            calcWindow.Owner = this;
            calcWindow.ShowDialog();
        }


        private void LoadSuppliers()
        {
            try
            {
                textBoxMaterialSupplier.Clear();

                string query = "SELECT SupplierID, SupplierName FROM suppliers ORDER BY SupplierName";

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    SqlCommand command = new SqlCommand(query, connection);
                    connection.Open();
                    SqlDataReader reader = command.ExecuteReader();

                    var suppliers = new List<string>();
                    while (reader.Read())
                    {
                        string supplierInfo = $"{reader.GetString(1)}";
                        suppliers.Add(supplierInfo);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки поставщиков: {ex.Message}");
            }
        }

        private string GetIdColumnName()
        {
            switch (currentTable)
            {
                case "partners": return "PartnerID";
                case "orders": return "OrderID";
                case "products": return "ProductID";
                case "materials": return "MaterialID";
                case "employees": return "EmployeeID";
                case "suppliers": return "SupplierID";
                default: return "ID";
            }
        }

        private void BtnMaterialAccounting_Click(object sender, RoutedEventArgs e)
        {
            var materialAccountingWindow = new MaterialAccountingWindow();
            materialAccountingWindow.Owner = this;
            materialAccountingWindow.ShowDialog();
        }

        // заполнение формы данными для режима редактирования
        private void DataGridViewDatabase_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dataGridViewDatabase.SelectedItem == null) return;

            DataRowView selectedRow = (DataRowView)dataGridViewDatabase.SelectedItem;

            switch (currentTable)
            {
                case "materials":
                    txtMaterialName.Text = selectedRow["MaterialName"]?.ToString() ?? "";
                    string supplierName = selectedRow["SupplierName"]?.ToString() ?? "";
                    textBoxMaterialSupplier.Text = supplierName;
                    break;
            }
        }

        private void BtnLogout_Click(object sender, RoutedEventArgs e)
        {
            // сброс текущего пользователя
            App.CurrentUser = null;
            LoginWindow loginWindow = new LoginWindow();
            loginWindow.Show();

            this.Close();
        }
    }
}