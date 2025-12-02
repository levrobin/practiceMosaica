using Microsoft.Data.SqlClient;

public static class ProductionCalculator
{
    private static string connectionString = "Data Source=HUAWEI\\SQLEXPRESS;Initial Catalog=КомпанияМозаика;Integrated Security=True;TrustServerCertificate=true";

    public static int CalculateProductQuantity(int productTypeId, int materialTypeId, int rawMaterialAmount,
        double productParam1, double productParam2)
    {
        // проверка входных параметров
        if (productParam1 <= 0 || productParam2 <= 0 || rawMaterialAmount <= 0)
            return -1;

        // получение коэффициентов на основе существующих данных
        double productCoefficient = GetProductCoefficient(productTypeId);
        double lossPercentage = GetMaterialLossPercentage(materialTypeId);

        // Проверка существования типов
        if (productCoefficient == -1 || lossPercentage == -1)
            return -1;

        try
        {
            // количество сырья на одну единицу продукции
            double materialPerUnit = productParam1 * productParam2 * productCoefficient;

            // учет потерь сырья
            double effectiveMaterialAmount = rawMaterialAmount / (1 - lossPercentage / 100.0);

            // расчет количества продукции
            double productQuantity = effectiveMaterialAmount / materialPerUnit;

            return (int)Math.Floor(productQuantity);
        }
        catch
        {
            return -1;
        }
    }

    // коэффициенты на основе ProductType из таблицы products
    public static double GetProductCoefficient(int productTypeId)
    {
        try
        {
            string query = @"
                SELECT ProductType 
                FROM products 
                WHERE ProductID = @ProductTypeId";

            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@ProductTypeId", productTypeId);
                connection.Open();

                var result = command.ExecuteScalar();
                if (result != null && result != DBNull.Value)
                {
                    string productType = result.ToString();

                    // коэффициент на основе типа продукции
                    return productType.ToLower() switch
                    {
                        "мозаика" or "mosaic" => 1.8,    // Высший коэффициент - сложная технология
                        "плитка" or "tile" => 1.2,       // Стандартный коэффициент
                        "керамика" or "ceramic" => 1.3,  // Если появится такой тип
                        "кафель" => 1.1,                 // Альтернативное название плитки
                        _ => 1.0                         // стандартный коэффициент для неизвестных типов
                    };
                }
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Ошибка получения типа продукции: {ex.Message}");
        }

        return -1;
    }

    // процент потерь на основе MaterialType из таблицы materials
    public static double GetMaterialLossPercentage(int materialTypeId)
    {
        try
        {
            string query = @"
                SELECT MaterialType 
                FROM materials 
                WHERE MaterialID = @MaterialTypeId";

            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@MaterialTypeId", materialTypeId);
                connection.Open();

                var result = command.ExecuteScalar();
                if (result != null && result != DBNull.Value)
                {
                    string materialType = result.ToString();

                    // процент потерь на основе типа материала
                    return materialType.ToLower() switch
                    {
                        var t when t.Contains("сыпуч") => 5.0,
                        var t when t.Contains("жидко") => 3.0,
                        var t when t.Contains("хрупк") => 7.0,
                        var t when t.Contains("метал") => 2.0,
                        var t when t.Contains("порош") => 6.0,
                        var t when t.Contains("грану") => 4.0,
                        _ => 5.0 // стандартные потери
                    };
                }
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Ошибка получения типа материала: {ex.Message}");
        }

        return -1;
    }

    // список доступных продуктов
    public static Dictionary<int, string> GetAvailableProducts()
    {
        var products = new Dictionary<int, string>();

        try
        {
            string query = @"
                SELECT ProductID, ProductName, ProductType
                FROM products 
                ORDER BY ProductName";

            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                connection.Open();
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        int productId = reader.GetInt32(0);
                        string productName = reader.GetString(1);
                        string productType = reader.IsDBNull(2) ? "Стандарт" : reader.GetString(2);

                        double coefficient = GetProductCoefficient(productId);
                        string displayName = $"{productName} ({productType}) - коэф. {coefficient}";
                        products.Add(productId, displayName);
                    }
                }
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Ошибка получения продуктов: {ex.Message}");
        }

        return products;
    }

    // список доступных материалов
    public static Dictionary<int, string> GetAvailableMaterials()
    {
        var materials = new Dictionary<int, string>();

        try
        {
            string query = @"
                SELECT MaterialID, MaterialName, MaterialType
                FROM materials 
                ORDER BY MaterialName";

            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                connection.Open();
                using (SqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        int materialId = reader.GetInt32(0);
                        string materialName = reader.GetString(1);
                        string materialType = reader.IsDBNull(2) ? "Стандарт" : reader.GetString(2);

                        double lossPercent = GetMaterialLossPercentage(materialId);
                        string displayName = $"{materialName} ({materialType}) - потери {lossPercent}%";
                        materials.Add(materialId, displayName);
                    }
                }
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Ошибка получения материалов: {ex.Message}");
        }

        return materials;
    }

    // получение информации о продукте
    public static string GetProductInfo(int productId)
    {
        try
        {
            string query = @"
                SELECT ProductName, ProductType, CostPrice, ProductionTime
                FROM products 
                WHERE ProductID = @ProductId";

            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@ProductId", productId);
                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        string name = reader.GetString(0);
                        string type = reader.IsDBNull(1) ? "Не указан" : reader.GetString(1);
                        decimal costPrice = reader.IsDBNull(2) ? 0 : reader.GetDecimal(2);
                        int productionTime = reader.IsDBNull(3) ? 0 : reader.GetInt32(3);

                        double coefficient = GetProductCoefficient(productId);
                        return $"{name} ({type})\nКоэффициент: {coefficient}\nСебестоимость: {costPrice:C}\nВремя производства: {productionTime} дн.";
                    }
                }
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Ошибка получения информации о продукте: {ex.Message}");
        }

        return "Продукт не найден";
    }

    // получение информации о материале
    public static string GetMaterialInfo(int materialId)
    {
        try
        {
            string query = @"
                SELECT MaterialName, MaterialType, Cost, QuantityInStock, UnitOfMeasure
                FROM materials 
                WHERE MaterialID = @MaterialId";

            using (SqlConnection connection = new SqlConnection(connectionString))
            using (SqlCommand command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@MaterialId", materialId);
                connection.Open();

                using (SqlDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        string name = reader.GetString(0);
                        string type = reader.IsDBNull(1) ? "Не указан" : reader.GetString(1);
                        decimal cost = reader.IsDBNull(2) ? 0 : reader.GetDecimal(2);
                        decimal quantity = reader.IsDBNull(3) ? 0 : reader.GetDecimal(3);
                        string unit = reader.IsDBNull(4) ? "шт." : reader.GetString(4);

                        double lossPercent = GetMaterialLossPercentage(materialId);
                        return $"{name} ({type})\nПотери: {lossPercent}%\nЦена: {cost:C}/{unit}\nНа складе: {quantity} {unit}";
                    }
                }
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Ошибка получения информации о материале: {ex.Message}");
        }

        return "Материал не найден";
    }

    // все типы продукции для справки
    public static Dictionary<string, double> GetProductTypeCoefficients()
    {
        return new Dictionary<string, double>
        {
            { "Мозаика", 1.8 },    // Высокая сложность
            { "Плитка", 1.2 },     // Стандартная сложность
            { "Керамика", 1.3 },   // Средняя сложность
            { "Кафель", 1.1 }      // Простая плитка
        };
    }

    // все типы материалов для справки
    public static Dictionary<string, double> GetMaterialTypeLossPercentages()
    {
        return new Dictionary<string, double>
        {
            { "Мозаика", 1.8 },    // Высокая сложность
            { "Плитка", 1.2 },     // Стандартная сложность
            { "Керамика", 1.3 },   // Средняя сложность
            { "Кафель", 1.1 }      // Простая плитка
        };
    }
}