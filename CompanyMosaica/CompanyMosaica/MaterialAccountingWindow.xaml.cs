using Microsoft.Data.SqlClient;
using System.Collections.ObjectModel;
using System.Windows;

namespace CompanyMosaica
{
    public partial class MaterialAccountingWindow : Window
    {
        private string connectionString = "Data Source=HUAWEI\\SQLEXPRESS;Initial Catalog=КомпанияМозаика;Integrated Security=True;TrustServerCertificate=true";
        private List<MaterialInfo> materialsList = new List<MaterialInfo>();
        public MaterialAccountingWindow()
        {
            InitializeComponent();
            LoadMaterialsAccounting();
        }
        private void LoadMaterialsAccounting()
        {
            try
            {
                materialsList.Clear();
                materialsStackPanel.Children.Clear();

                string query = @"SELECT m.*, s.SupplierName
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
                            MaterialName = reader.IsDBNull(1) ? "" : reader.GetString(1),
                            MaterialType = reader.IsDBNull(2) ? "Не указан" : reader.GetString(2),
                            PackageQuantity = reader.IsDBNull(4) ? 0 : reader.GetDecimal(4),
                            UnitOfMeasure = reader.IsDBNull(5) ? "" : reader.GetString(5),
                            Cost = reader.IsDBNull(6) ? 0 : reader.GetDecimal(6),
                            QuantityInStock = reader.IsDBNull(7) ? 0 : reader.GetDecimal(7),
                            MinQuantity = reader.IsDBNull(8) ? 0 : reader.GetDecimal(8),
                            SupplierName = reader.IsDBNull(9) ? "" : reader.GetString(9)
                        };

                        materialsList.Add(material);
                        AddMaterialCardToUI(material);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки материалов: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void AddMaterialCardToUI(MaterialInfo material)
        {
            var materialCard = new MaterialCard();
            materialCard.SetMaterial(material);

            materialsStackPanel.Children.Add(materialCard);
        }
        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
