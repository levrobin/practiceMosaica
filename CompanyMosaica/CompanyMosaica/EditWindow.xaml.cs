using Microsoft.Data.SqlClient;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace CompanyMosaica
{
    public partial class EditWindow : Window
    {
        private string connectionString = "Data Source=HUAWEI\\SQLEXPRESS;Initial Catalog=КомпанияМозаика;Integrated Security=True;TrustServerCertificate=true";
        private string currentTable;
        private int? editId;
        private bool isEditMode => editId.HasValue;

        public EditWindow(string tableName)
        {
            currentTable = tableName;
            InitializeComponent();
            InitializeForm();
        }

        public EditWindow(string tableName, int id) : this(tableName)
        {
            editId = id;
            lblTitle.Text = $"Редактирование {GetTableDisplayName()}";
            LoadData();
        }

        private string GetTableDisplayName()
        {
            switch (currentTable)
            {
                case "partners": return "партнера";
                case "orders": return "заявки";
                case "products": return "продукции";
                case "materials": return "материала";
                case "employees": return "сотрудника";
                case "suppliers": return "поставщика";
                default: return "записи";
            }
        }

        private void InitializeForm()
        {
            lblTitle.Text = isEditMode ? $"Редактирование {GetTableDisplayName()}" : $"Добавление {GetTableDisplayName()}";
            ShowFormPanel();
            ClearErrors();
            LoadSuppliersComboBox();
        }

        private void ShowFormPanel()
        {
            materialPanel.Visibility = Visibility.Collapsed;
            partnerPanel.Visibility = Visibility.Collapsed;
            orderPanel.Visibility = Visibility.Collapsed;
            productPanel.Visibility = Visibility.Collapsed;
            employeePanel.Visibility = Visibility.Collapsed;
            supplierPanel.Visibility = Visibility.Collapsed;

            switch (currentTable)
            {
                case "materials":
                    materialPanel.Visibility = Visibility.Visible;
                    break;
                case "partners":
                    partnerPanel.Visibility = Visibility.Visible;
                    break;
                case "orders":
                    orderPanel.Visibility = Visibility.Visible;
                    break;
                case "products":
                    productPanel.Visibility = Visibility.Visible;
                    break;
                case "employees":
                    employeePanel.Visibility = Visibility.Visible;
                    break;
                case "suppliers":
                    supplierPanel.Visibility = Visibility.Visible;
                    break;
            }
        }

        private void LoadSuppliersComboBox()
        {
            try
            {
                cmbSupplier.Items.Clear();
                string query = "SELECT SupplierID, SupplierName FROM suppliers ORDER BY SupplierName";

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    SqlCommand command = new SqlCommand(query, connection);
                    connection.Open();
                    SqlDataReader reader = command.ExecuteReader();

                    while (reader.Read())
                    {
                        cmbSupplier.Items.Add(new
                        {
                            SupplierID = reader.GetInt32(0),
                            SupplierName = reader.GetString(1)
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                ShowError($"Ошибка загрузки поставщиков: {ex.Message}");
            }
        }

        private void LoadData()
        {
            if (!isEditMode) return;

            try
            {
                string query = GetSelectQuery();

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@ID", editId.Value);
                    connection.Open();
                    SqlDataReader reader = command.ExecuteReader();

                    if (reader.Read())
                    {
                        FillFormFields(reader);
                    }
                }
            }
            catch (Exception ex)
            {
                ShowError($"Ошибка загрузки данных: {ex.Message}");
            }
        }

        private string GetSelectQuery()
        {
            switch (currentTable)
            {
                case "materials":
                    return @"SELECT m.MaterialID, m.MaterialName, m.MaterialType, m.SupplierID, 
                            m.PackageQuantity, m.UnitOfMeasure, m.Cost, 
                            m.QuantityInStock, m.MinQuantity, s.SupplierName
                     FROM materials m 
                     LEFT JOIN suppliers s ON m.SupplierID = s.SupplierID
                     WHERE m.MaterialID = @ID";
                case "partners":
                    return "SELECT PartnerID, PartnerType, CompanyName, LegalAddress, INN, DirectorName, Phone, Email, Rating FROM partners WHERE PartnerID = @ID";
                case "orders":
                    return "SELECT OrderID, PartnerID, EmployeeID, OrderDate, Status, TotalAmount, PrepaymentAmount FROM orders WHERE OrderID = @ID";
                case "products":
                    return "SELECT ProductID, Article, ProductName, ProductType, MinPartnerPrice, ProductionTime, CostPrice, WorkshopNumber FROM products WHERE ProductID = @ID";
                case "employees":
                    return "SELECT EmployeeID, FullName, RoleID, BirthDate, PassportData, Phone, Email FROM employees WHERE EmployeeID = @ID";
                case "suppliers":
                    return "SELECT SupplierID, SupplierName, INN, LegalAddress, ContactPerson, Phone, Email, Rating, StartDate FROM suppliers WHERE SupplierID = @ID";
                default:
                    return $"SELECT * FROM {currentTable} WHERE {GetIdColumnName()} = @ID";
            }
        }

        private void FillFormFields(SqlDataReader reader)
        {
            switch (currentTable)
            {
                case "materials":
                    txtMaterialName.Text = reader.IsDBNull(1) ? "" : reader.GetString(1);

                    string materialType = reader.IsDBNull(2) ? "" : reader.GetString(2);
                    foreach (ComboBoxItem item in cmbMaterialType.Items)
                    {
                        if (item.Content.ToString() == materialType)
                        {
                            cmbMaterialType.SelectedItem = item;
                            break;
                        }
                    }

                    int supplierId = reader.IsDBNull(3) ? 0 : reader.GetInt32(3);
                    foreach (dynamic supplier in cmbSupplier.Items)
                    {
                        if (supplier.SupplierID == supplierId)
                        {
                            cmbSupplier.SelectedItem = supplier;
                            break;
                        }
                    }

                    txtPackageQuantity.Text = reader.IsDBNull(4) ? "0" : reader.GetDecimal(4).ToString();

                    string unit = reader.IsDBNull(5) ? "" : reader.GetString(5);
                    foreach (ComboBoxItem item in cmbUnitOfMeasure.Items)
                    {
                        if (item.Content.ToString() == unit)
                        {
                            cmbUnitOfMeasure.SelectedItem = item;
                            break;
                        }
                    }

                    txtCost.Text = reader.IsDBNull(6) ? "0" : reader.GetDecimal(6).ToString("F2");
                    txtQuantityInStock.Text = reader.IsDBNull(7) ? "0" : reader.GetDecimal(7).ToString();
                    txtMinQuantity.Text = reader.IsDBNull(8) ? "0" : reader.GetDecimal(8).ToString();
                    break;

                case "partners":
                    txtCompanyName.Text = reader.IsDBNull(reader.GetOrdinal("CompanyName")) ? "" : reader["CompanyName"].ToString();
                    txtPartnerType.Text = reader.IsDBNull(reader.GetOrdinal("PartnerType")) ? "" : reader["PartnerType"].ToString();
                    txtINN.Text = reader.IsDBNull(reader.GetOrdinal("INN")) ? "" : reader["INN"].ToString();
                    txtDirectorsName.Text = reader.IsDBNull(reader.GetOrdinal("DirectorName")) ? "" : reader["DirectorName"].ToString();
                    txtPhone.Text = reader.IsDBNull(reader.GetOrdinal("Phone")) ? "" : reader["Phone"].ToString();
                    txtEmail.Text = reader.IsDBNull(reader.GetOrdinal("Email")) ? "" : reader["Email"].ToString();
                    txtLegalAddress.Text = reader.IsDBNull(reader.GetOrdinal("LegalAddress")) ? "" : reader["LegalAddress"].ToString();
                    txtRating.Text = reader.IsDBNull(reader.GetOrdinal("Rating")) ? "0" : reader["Rating"].ToString();
                    break;

                case "orders":
                    txtOrderPartnerID.Text = reader.IsDBNull(reader.GetOrdinal("PartnerID")) ? "" : reader["PartnerID"].ToString();
                    txtOrderEmployeeID.Text = reader.IsDBNull(reader.GetOrdinal("EmployeeID")) ? "" : reader["EmployeeID"].ToString();
                    txtOrderDate.Text = reader.IsDBNull(reader.GetOrdinal("OrderDate")) ? "" : reader["OrderDate"].ToString();
                    txtOrderStatus.Text = reader.IsDBNull(reader.GetOrdinal("Status")) ? "" : reader["Status"].ToString();
                    txtOrderTotalAmount.Text = reader.IsDBNull(reader.GetOrdinal("TotalAmount")) ? "" : reader["TotalAmount"].ToString();
                    txtOrderPrepaymentAmount.Text = reader.IsDBNull(reader.GetOrdinal("PrepaymentAmount")) ? "" : reader["PrepaymentAmount"].ToString();
                    break;

                case "products":
                    txtProductArticle.Text = reader.IsDBNull(reader.GetOrdinal("Article")) ? "" : reader["Article"].ToString();
                    txtProductName.Text = reader.IsDBNull(reader.GetOrdinal("ProductName")) ? "" : reader["ProductName"].ToString();
                    txtProductType.Text = reader.IsDBNull(reader.GetOrdinal("ProductType")) ? "" : reader["ProductType"].ToString();
                    txtProductMinPrice.Text = reader.IsDBNull(reader.GetOrdinal("MinPartnerPrice")) ? "" : reader["MinPartnerPrice"].ToString();
                    txtProductProductionTime.Text = reader.IsDBNull(reader.GetOrdinal("ProductionTime")) ? "" : reader["ProductionTime"].ToString();
                    txtProductCostPrice.Text = reader.IsDBNull(reader.GetOrdinal("CostPrice")) ? "" : reader["CostPrice"].ToString();
                    txtProductWorkshop.Text = reader.IsDBNull(reader.GetOrdinal("WorkshopNumber")) ? "" : reader["WorkshopNumber"].ToString();
                    break;

                case "employees":
                    txtEmployeeFullName.Text = reader.IsDBNull(reader.GetOrdinal("FullName")) ? "" : reader["FullName"].ToString();
                    txtEmployeeRoleID.Text = reader.IsDBNull(reader.GetOrdinal("RoleID")) ? "" : reader["RoleID"].ToString();
                    txtEmployeeBirthDate.Text = reader.IsDBNull(reader.GetOrdinal("BirthDate")) ? "" : reader["BirthDate"].ToString();
                    txtEmployeePassport.Text = reader.IsDBNull(reader.GetOrdinal("PassportData")) ? "" : reader["PassportData"].ToString();
                    txtEmployeePhone.Text = reader.IsDBNull(reader.GetOrdinal("Phone")) ? "" : reader["Phone"].ToString();
                    txtEmployeeEmail.Text = reader.IsDBNull(reader.GetOrdinal("Email")) ? "" : reader["Email"].ToString();
                    break;

                case "suppliers":
                    txtSupplierName.Text = reader.IsDBNull(reader.GetOrdinal("SupplierName")) ? "" : reader["SupplierName"].ToString();
                    txtSupplierINN.Text = reader.IsDBNull(reader.GetOrdinal("INN")) ? "" : reader["INN"].ToString();
                    txtSupplierLegalAddress.Text = reader.IsDBNull(reader.GetOrdinal("LegalAddress")) ? "" : reader["LegalAddress"].ToString();
                    txtSupplierContactPerson.Text = reader.IsDBNull(reader.GetOrdinal("ContactPerson")) ? "" : reader["ContactPerson"].ToString();
                    txtSupplierPhone.Text = reader.IsDBNull(reader.GetOrdinal("Phone")) ? "" : reader["Phone"].ToString();
                    txtSupplierEmail.Text = reader.IsDBNull(reader.GetOrdinal("Email")) ? "" : reader["Email"].ToString();
                    txtSupplierRating.Text = reader.IsDBNull(reader.GetOrdinal("Rating")) ? "0" : reader["Rating"].ToString();
                    txtSupplierStartDate.Text = reader.IsDBNull(reader.GetOrdinal("StartDate")) ? "" : reader.GetDateTime(reader.GetOrdinal("StartDate")).ToString("yyyy-MM-dd");
                    break;
            }
        }

        public void SaveData()
        {
            try
            {
                if (!ValidateForm()) return;

                string query = isEditMode ? GetUpdateQuery() : GetInsertQuery();

                using (SqlConnection connection = new SqlConnection(connectionString))
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    AddParameters(command);

                    if (isEditMode)
                    {
                        command.Parameters.AddWithValue("@ID", editId.Value);
                    }

                    connection.Open();
                    int result = command.ExecuteNonQuery();

                    if (result > 0)
                    {
                        MessageBox.Show($"Запись успешно {(isEditMode ? "обновлена" : "добавлена")}", "Успех",
                            MessageBoxButton.OK, MessageBoxImage.Information);

                        this.DialogResult = true;
                        this.Close();
                    }
                    else
                    {
                        ShowError("Не удалось сохранить запись");
                    }
                }
            }
            catch (SqlException sqlEx)
            {
                ShowError($"Ошибка базы данных: {sqlEx.Message}");
            }
            catch (Exception ex)
            {
                ShowError($"Ошибка сохранения: {ex.Message}");
            }
        }

        private string GetInsertQuery()
        {
            switch (currentTable)
            {
                case "materials":
                    return @"INSERT INTO materials (MaterialName, MaterialType, SupplierID, PackageQuantity, UnitOfMeasure, Cost, QuantityInStock, MinQuantity) 
                             VALUES (@MaterialName, @MaterialType, @SupplierID, @PackageQuantity, @UnitOfMeasure, @Cost, @QuantityInStock, @MinQuantity)";
                case "partners":
                    return @"INSERT INTO partners (PartnerType, CompanyName, LegalAddress, INN, DirectorName, Phone, Email, Rating) 
                             VALUES (@PartnerType, @CompanyName, @LegalAddress, @INN, @DirectorName, @Phone, @Email, @Rating)";
                case "orders":
                    return @"INSERT INTO orders (PartnerID, EmployeeID, OrderDate, Status, TotalAmount, PrepaymentAmount) 
                             VALUES (@PartnerID, @EmployeeID, @OrderDate, @Status, @TotalAmount, @PrepaymentAmount)";
                case "products":
                    return @"INSERT INTO products (Article, ProductName, ProductType, MinPartnerPrice, ProductionTime, CostPrice, WorkshopNumber) 
                             VALUES (@Article, @ProductName, @ProductType, @MinPartnerPrice, @ProductionTime, @CostPrice, @WorkshopNumber)";
                case "employees":
                    return @"INSERT INTO employees (FullName, RoleID, BirthDate, PassportData, Phone, Email) 
                             VALUES (@FullName, @RoleID, @BirthDate, @PassportData, @Phone, @Email)";
                case "suppliers":
                    return @"INSERT INTO suppliers (SupplierName, INN, LegalAddress, ContactPerson, Phone, Email, Rating, StartDate) 
                             VALUES (@SupplierName, @INN, @LegalAddress, @ContactPerson, @Phone, @Email, @Rating, @StartDate)";
                default:
                    return $"INSERT INTO {currentTable} (...) VALUES (...)";
            }
        }

        private string GetUpdateQuery()
        {
            switch (currentTable)
            {
                case "materials":
                    return @"UPDATE materials SET 
                             MaterialName = @MaterialName,
                             MaterialType = @MaterialType,
                             SupplierID = @SupplierID, 
                             PackageQuantity = @PackageQuantity,
                             UnitOfMeasure = @UnitOfMeasure,
                             Cost = @Cost,
                             QuantityInStock = @QuantityInStock,
                             MinQuantity = @MinQuantity
                             WHERE MaterialID = @ID";
                case "partners":
                    return @"UPDATE partners SET 
                             PartnerType = @PartnerType, 
                             CompanyName = @CompanyName, 
                             LegalAddress = @LegalAddress,
                             INN = @INN,
                             DirectorName = @DirectorName,
                             Phone = @Phone,
                             Email = @Email,
                             Rating = @Rating
                             WHERE PartnerID = @ID";
                case "orders":
                    return @"UPDATE orders SET 
                             PartnerID = @PartnerID, 
                             EmployeeID = @EmployeeID, 
                             OrderDate = @OrderDate,
                             Status = @Status,
                             TotalAmount = @TotalAmount,
                             PrepaymentAmount = @PrepaymentAmount
                             WHERE OrderID = @ID";
                case "products":
                    return @"UPDATE products SET 
                             Article = @Article, 
                             ProductName = @ProductName, 
                             ProductType = @ProductType,
                             MinPartnerPrice = @MinPartnerPrice,
                             ProductionTime = @ProductionTime,
                             CostPrice = @CostPrice,
                             WorkshopNumber = @WorkshopNumber
                             WHERE ProductID = @ID";
                case "employees":
                    return @"UPDATE employees SET 
                             FullName = @FullName, 
                             RoleID = @RoleID, 
                             BirthDate = @BirthDate,
                             PassportData = @PassportData,
                             Phone = @Phone,
                             Email = @Email
                             WHERE EmployeeID = @ID";
                case "suppliers":
                    return @"UPDATE suppliers SET 
                             SupplierName = @SupplierName, 
                             INN = @INN, 
                             LegalAddress = @LegalAddress,
                             ContactPerson = @ContactPerson,
                             Phone = @Phone,
                             Email = @Email,
                             Rating = @Rating,
                             StartDate = @StartDate
                             WHERE SupplierID = @ID";
                default:
                    return $"UPDATE {currentTable} SET ... WHERE {GetIdColumnName()} = @ID";
            }
        }

        private void AddParameters(SqlCommand command)
        {
            switch (currentTable)
            {
                case "materials":
                    dynamic selectedSupplier = cmbSupplier.SelectedItem;
                    command.Parameters.AddWithValue("@MaterialName", txtMaterialName.Text.Trim());
                    command.Parameters.AddWithValue("@MaterialType", ((ComboBoxItem)cmbMaterialType.SelectedItem).Content.ToString());
                    command.Parameters.AddWithValue("@SupplierID", selectedSupplier.SupplierID);
                    command.Parameters.AddWithValue("@PackageQuantity", decimal.Parse(txtPackageQuantity.Text));
                    command.Parameters.AddWithValue("@UnitOfMeasure", ((ComboBoxItem)cmbUnitOfMeasure.SelectedItem).Content.ToString());
                    command.Parameters.AddWithValue("@Cost", decimal.Parse(txtCost.Text));
                    command.Parameters.AddWithValue("@QuantityInStock", decimal.Parse(txtQuantityInStock.Text));
                    command.Parameters.AddWithValue("@MinQuantity", decimal.Parse(txtMinQuantity.Text));
                    break;

                case "partners":
                    command.Parameters.AddWithValue("@PartnerType", txtPartnerType.Text);
                    command.Parameters.AddWithValue("@CompanyName", txtCompanyName.Text);
                    command.Parameters.AddWithValue("@LegalAddress", txtLegalAddress.Text);
                    command.Parameters.AddWithValue("@INN", txtINN.Text);
                    command.Parameters.AddWithValue("@DirectorName", txtDirectorsName.Text);
                    command.Parameters.AddWithValue("@Phone", txtPhone.Text);
                    command.Parameters.AddWithValue("@Email", txtEmail.Text);
                    command.Parameters.AddWithValue("@Rating", Convert.ToDecimal(txtRating.Text));
                    break;

                case "orders":
                    command.Parameters.AddWithValue("@PartnerID", Convert.ToInt32(txtOrderPartnerID.Text));
                    command.Parameters.AddWithValue("@EmployeeID", Convert.ToInt32(txtOrderEmployeeID.Text));
                    command.Parameters.AddWithValue("@OrderDate", DateTime.Parse(txtOrderDate.Text));
                    command.Parameters.AddWithValue("@Status", txtOrderStatus.Text);
                    command.Parameters.AddWithValue("@TotalAmount", Convert.ToDecimal(txtOrderTotalAmount.Text));
                    command.Parameters.AddWithValue("@PrepaymentAmount", Convert.ToDecimal(txtOrderPrepaymentAmount.Text));
                    break;

                case "products":
                    command.Parameters.AddWithValue("@Article", txtProductArticle.Text);
                    command.Parameters.AddWithValue("@ProductName", txtProductName.Text);
                    command.Parameters.AddWithValue("@ProductType", txtProductType.Text);
                    command.Parameters.AddWithValue("@MinPartnerPrice", Convert.ToDecimal(txtProductMinPrice.Text));
                    command.Parameters.AddWithValue("@ProductionTime", Convert.ToInt32(txtProductProductionTime.Text));
                    command.Parameters.AddWithValue("@CostPrice", Convert.ToDecimal(txtProductCostPrice.Text));
                    command.Parameters.AddWithValue("@WorkshopNumber", Convert.ToInt32(txtProductWorkshop.Text));
                    break;

                case "employees":
                    command.Parameters.AddWithValue("@FullName", txtEmployeeFullName.Text);
                    command.Parameters.AddWithValue("@RoleID", Convert.ToInt32(txtEmployeeRoleID.Text));
                    command.Parameters.AddWithValue("@BirthDate", DateTime.Parse(txtEmployeeBirthDate.Text));
                    command.Parameters.AddWithValue("@PassportData", txtEmployeePassport.Text);
                    command.Parameters.AddWithValue("@Phone", txtEmployeePhone.Text);
                    command.Parameters.AddWithValue("@Email", txtEmployeeEmail.Text);
                    break;

                case "suppliers":
                    command.Parameters.AddWithValue("@SupplierName", txtSupplierName.Text);
                    command.Parameters.AddWithValue("@INN", txtSupplierINN.Text);
                    command.Parameters.AddWithValue("@LegalAddress", txtSupplierLegalAddress.Text);
                    command.Parameters.AddWithValue("@ContactPerson", txtSupplierContactPerson.Text);
                    command.Parameters.AddWithValue("@Phone", txtSupplierPhone.Text);
                    command.Parameters.AddWithValue("@Email", txtSupplierEmail.Text);
                    break;
            }
        }

        private bool ValidateForm()
        {
            ClearErrors();
            bool isValid = true;

            switch (currentTable)
            {
                case "materials":
                    isValid &= ValidateMaterialForm();
                    break;
                case "partners":
                    isValid &= ValidatePartnerForm();
                    break;
                case "orders":
                    isValid &= ValidateOrderForm();
                    break;
                case "products":
                    isValid &= ValidateProductForm();
                    break;
                case "employees":
                    isValid &= ValidateEmployeeForm();
                    break;
                case "suppliers":
                    isValid &= ValidateSupplierForm();
                    break;
            }

            return isValid;
        }

        public bool ValidateMaterialForm()
        {
            bool isValid = true;

            if (string.IsNullOrWhiteSpace(txtMaterialName.Text))
            {
                ShowError(txtNameError, "Введите наименование материала");
                isValid = false;
            }

            if (cmbMaterialType.SelectedItem == null)
            {
                ShowError(txtMaterialTypeError, "Выберите тип материала");
                isValid = false;
            }

            if (cmbSupplier.SelectedItem == null)
            {
                ShowError(txtSupplierError, "Выберите поставщика");
                isValid = false;
            }

            if (!decimal.TryParse(txtQuantityInStock.Text, out decimal quantity) || quantity < 0)
            {
                ShowError(txtQuantityError, "Введите корректное количество");
                isValid = false;
            }

            if (cmbUnitOfMeasure.SelectedItem == null)
            {
                ShowError(txtUnitError, "Выберите единицу измерения");
                isValid = false;
            }

            if (!decimal.TryParse(txtPackageQuantity.Text, out decimal packageQty) || packageQty <= 0)
            {
                ShowError(txtPackageError, "Введите корректное количество в упаковке");
                isValid = false;
            }

            if (!decimal.TryParse(txtMinQuantity.Text, out decimal minQty) || minQty < 0)
            {
                ShowError(txtMinQuantityError, "Минимальное количество не может быть отрицательным");
                isValid = false;
            }

            if (!decimal.TryParse(txtCost.Text, out decimal cost) || cost < 0)
            {
                ShowError(txtCostError, "Цена не может быть отрицательной");
                isValid = false;
            }

            return isValid;
        }

        private bool ValidatePartnerForm()
        {
            bool isValid = true;

            if (string.IsNullOrWhiteSpace(txtCompanyName.Text))
            {
                ShowError("Введите название компании");
                isValid = false;
            }

            if (string.IsNullOrWhiteSpace(txtPartnerType.Text))
            {
                ShowError("Введите тип партнера");
                isValid = false;
            }

            if (!double.TryParse(txtRating.Text, out double rating) || rating < 0)
            {
                ShowError("Рейтинг должен быть положительным числом");
                isValid = false;
            }

            return isValid;
        }

        private bool ValidateOrderForm()
        {
            bool isValid = true;

            if (!int.TryParse(txtOrderPartnerID.Text, out int partnerId) || partnerId <= 0)
            {
                ShowError("ID партнера должен быть положительным числом");
                isValid = false;
            }

            if (!int.TryParse(txtOrderEmployeeID.Text, out int employeeId) || employeeId <= 0)
            {
                ShowError("ID сотрудника должен быть положительным числом");
                isValid = false;
            }

            if (!DateTime.TryParse(txtOrderDate.Text, out DateTime orderDate))
            {
                ShowError("Введите корректную дату заявки");
                isValid = false;
            }

            if (!decimal.TryParse(txtOrderTotalAmount.Text, out decimal totalAmount) || totalAmount < 0)
            {
                ShowError("Общая сумма не может быть отрицательной");
                isValid = false;
            }

            if (!decimal.TryParse(txtOrderPrepaymentAmount.Text, out decimal prepayment) || prepayment < 0)
            {
                ShowError("Предоплата не может быть отрицательной");
                isValid = false;
            }

            return isValid;
        }

        private bool ValidateProductForm()
        {
            bool isValid = true;

            if (string.IsNullOrWhiteSpace(txtProductArticle.Text))
            {
                ShowError("Введите артикул продукции");
                isValid = false;
            }

            if (string.IsNullOrWhiteSpace(txtProductName.Text))
            {
                ShowError("Введите название продукции");
                isValid = false;
            }

            if (!decimal.TryParse(txtProductMinPrice.Text, out decimal minPrice) || minPrice < 0)
            {
                ShowError("Минимальная цена не может быть отрицательной");
                isValid = false;
            }

            if (!int.TryParse(txtProductProductionTime.Text, out int productionTime) || productionTime <= 0)
            {
                ShowError("Время производства должно быть положительным числом");
                isValid = false;
            }

            if (!decimal.TryParse(txtProductCostPrice.Text, out decimal costPrice) || costPrice < 0)
            {
                ShowError("Себестоимость не может быть отрицательной");
                isValid = false;
            }

            if (!int.TryParse(txtProductWorkshop.Text, out int workshop) || workshop <= 0)
            {
                ShowError("Номер цеха должен быть положительным числом");
                isValid = false;
            }

            return isValid;
        }

        private bool ValidateEmployeeForm()
        {
            bool isValid = true;

            if (string.IsNullOrWhiteSpace(txtEmployeeFullName.Text))
            {
                ShowError("Введите ФИО сотрудника");
                isValid = false;
            }

            if (!int.TryParse(txtEmployeeRoleID.Text, out int roleId) || roleId <= 0)
            {
                ShowError("ID роли должен быть положительным числом");
                isValid = false;
            }

            if (!DateTime.TryParse(txtEmployeeBirthDate.Text, out DateTime birthDate))
            {
                ShowError("Введите корректную дату рождения");
                isValid = false;
            }

            return isValid;
        }

        private bool ValidateSupplierForm()
        {
            bool isValid = true;

            if (string.IsNullOrWhiteSpace(txtSupplierName.Text))
            {
                ShowError("Введите название поставщика");
                isValid = false;
            }

            if (string.IsNullOrWhiteSpace(txtSupplierINN.Text))
            {
                ShowError("Введите ИНН поставщика");
                isValid = false;
            }

            return isValid;
        }

        private void ShowError(TextBlock errorControl, string message)
        {
            errorControl.Text = message;
            errorControl.Visibility = Visibility.Visible;
        }

        private void ShowError(string message)
        {
            txtError.Text = message;
            borderError.Visibility = Visibility.Visible;
        }

        private void ClearErrors()
        {
            txtNameError.Visibility = Visibility.Collapsed;
            txtMaterialTypeError.Visibility = Visibility.Collapsed;
            txtSupplierError.Visibility = Visibility.Collapsed;
            txtUnitError.Visibility = Visibility.Collapsed;
            txtQuantityError.Visibility = Visibility.Collapsed;
            txtPackageError.Visibility = Visibility.Collapsed;
            txtMinQuantityError.Visibility = Visibility.Collapsed;
            txtCostError.Visibility = Visibility.Collapsed;
            borderError.Visibility = Visibility.Collapsed;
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

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            SaveData();
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }

        // проверка ввода чисел
        private void NumberValidationTextBox(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !IsTextAllowed(e.Text);
        }

        private void DecimalValidationTextBox(object sender, TextCompositionEventArgs e)
        {
            TextBox textBox = sender as TextBox;
            string newText = textBox.Text + e.Text;
            e.Handled = !IsDecimalTextAllowed(newText);
        }

        private bool IsTextAllowed(string text)
        {
            return text.All(c => char.IsDigit(c));
        }

        private bool IsDecimalTextAllowed(string text)
        {
            return text.All(c => char.IsDigit(c) || c == '.' || c == ',') &&
                   text.Count(c => c == '.' || c == ',') <= 1;
        }

        private void TextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            ClearErrors();
        }

        private void ComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ClearErrors();
        }
    }
}