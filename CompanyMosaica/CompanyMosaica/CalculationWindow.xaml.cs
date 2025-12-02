using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace CompanyMosaica
{
    public partial class CalculationWindow : Window
    {
        private Dictionary<int, string> availableProducts;
        private Dictionary<int, string> availableMaterials;
        private Dictionary<string, double> productCoefficients;
        private Dictionary<string, double> materialLossPercentages;

        public CalculationWindow()
        {
            InitializeComponent();
            LoadData();
            SetupEventHandlers();
        }

        private void LoadData()
        {
            try
            {
                // загрузка данных из БД
                availableProducts = ProductionCalculator.GetAvailableProducts();
                availableMaterials = ProductionCalculator.GetAvailableMaterials();
                productCoefficients = ProductionCalculator.GetProductTypeCoefficients();
                materialLossPercentages = ProductionCalculator.GetMaterialTypeLossPercentages();

                // установка значений по умолчанию если есть данные
                if (availableProducts.Count > 0)
                {
                    txtProductTypeId.Text = availableProducts.Keys.First().ToString();
                    UpdateProductTypeInfo();
                }
                if (availableMaterials.Count > 0)
                {
                    txtMaterialTypeId.Text = availableMaterials.Keys.First().ToString();
                    UpdateMaterialTypeInfo();
                }

                ShowCoefficientsHelp();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ShowCoefficientsHelp()
        {
            string helpText = "Справка по коэффициентам производства\n\n";

            helpText += "Типы продукции (коэффициенты):\n";
            foreach (var coeff in productCoefficients)
            {
                helpText += $"- {coeff.Key}: коэффициент {coeff.Value}\n";
            }

            helpText += "\nТипы материалов (процент потерь):\n";
            foreach (var loss in materialLossPercentages)
            {
                helpText += $"- {loss.Key}: {loss.Value}% потерь\n";
            }

            helpText += "\nФормула расчета:\n";
            helpText += "Количество_продукции = Сырьё / (Параметр1 × Параметр2 × Коэффициент_продукции)\n";
            helpText += "С учетом потерь материала\n\n";

            txtHelp.Text = helpText;
        }

        private void SetupEventHandlers()
        {
            txtProductTypeId.TextChanged += (s, e) => UpdateProductTypeInfo();
            txtMaterialTypeId.TextChanged += (s, e) => UpdateMaterialTypeInfo();
        }

        private void UpdateProductTypeInfo()
        {
            if (int.TryParse(txtProductTypeId.Text, out int productId) &&
                availableProducts.ContainsKey(productId))
            {
                string detailedInfo = ProductionCalculator.GetProductInfo(productId);
                txtProductTypeInfo.Text = detailedInfo;
                txtProductTypeInfo.Foreground = Brushes.Green;
            }
            else
            {
                txtProductTypeInfo.Text = "Продукт не найден\nИспользуйте ID из списка доступных продуктов";
                txtProductTypeInfo.Foreground = Brushes.Red;
            }
        }

        private void UpdateMaterialTypeInfo()
        {
            if (int.TryParse(txtMaterialTypeId.Text, out int materialId) &&
                availableMaterials.ContainsKey(materialId))
            {
                string detailedInfo = ProductionCalculator.GetMaterialInfo(materialId);
                txtMaterialTypeInfo.Text = detailedInfo;
                txtMaterialTypeInfo.Foreground = Brushes.Green;
            }
            else
            {
                txtMaterialTypeInfo.Text = "Материал не найден\nИспользуйте ID из списка доступных материалов";
                txtMaterialTypeInfo.Foreground = Brushes.Red;
            }
        }

        private void NumberValidationTextBox(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !IsTextAllowed(e.Text);
        }

        private void DecimalValidationTextBox(object sender, TextCompositionEventArgs e)
        {
            if (e.Text == "." || e.Text == ",")
            {
                TextBox textBox = sender as TextBox;
                string currentText = textBox.Text;

                // нет ли разделителя в тексте
                if (currentText.Contains('.') || currentText.Contains(','))
                {
                    e.Handled = true;
                }
                else
                {
                    e.Handled = false;
                }
                return;
            }

            e.Handled = !IsTextAllowed(e.Text);
        }

        private bool IsTextAllowed(string text)
        {
            return text.All(c => char.IsDigit(c));
        }

        // увеличение/уменьшение значений
        private void ProductTypeId_Up_Click(object sender, RoutedEventArgs e)
        {
            if (int.TryParse(txtProductTypeId.Text, out int value))
            {
                int newValue = value + 1;
                if (availableProducts.ContainsKey(newValue))
                {
                    txtProductTypeId.Text = newValue.ToString();
                }
                else
                {
                    // следующий доступный ID
                    var nextAvailable = availableProducts.Keys.Where(k => k > value).OrderBy(k => k).FirstOrDefault();
                    if (nextAvailable > 0)
                        txtProductTypeId.Text = nextAvailable.ToString();
                }
            }
        }

        private void ProductTypeId_Down_Click(object sender, RoutedEventArgs e)
        {
            if (int.TryParse(txtProductTypeId.Text, out int value) && value > 1)
            {
                int newValue = value - 1;
                if (availableProducts.ContainsKey(newValue))
                {
                    txtProductTypeId.Text = newValue.ToString();
                }
                else
                {
                    // предыдущий доступный ID
                    var prevAvailable = availableProducts.Keys.Where(k => k < value).OrderByDescending(k => k).FirstOrDefault();
                    if (prevAvailable > 0)
                        txtProductTypeId.Text = prevAvailable.ToString();
                }
            }
        }

        private void MaterialTypeId_Up_Click(object sender, RoutedEventArgs e)
        {
            if (int.TryParse(txtMaterialTypeId.Text, out int value))
            {
                int newValue = value + 1;
                if (availableMaterials.ContainsKey(newValue))
                {
                    txtMaterialTypeId.Text = newValue.ToString();
                }
                else
                {
                    // следующий доступный ID
                    var nextAvailable = availableMaterials.Keys.Where(k => k > value).OrderBy(k => k).FirstOrDefault();
                    if (nextAvailable > 0)
                        txtMaterialTypeId.Text = nextAvailable.ToString();
                }
            }
        }

        private void MaterialTypeId_Down_Click(object sender, RoutedEventArgs e)
        {
            if (int.TryParse(txtMaterialTypeId.Text, out int value) && value > 1)
            {
                int newValue = value - 1;
                if (availableMaterials.ContainsKey(newValue))
                {
                    txtMaterialTypeId.Text = newValue.ToString();
                }
                else
                {
                    // предыдущий доступный ID
                    var prevAvailable = availableMaterials.Keys.Where(k => k < value).OrderByDescending(k => k).FirstOrDefault();
                    if (prevAvailable > 0)
                        txtMaterialTypeId.Text = prevAvailable.ToString();
                }
            }
        }

        private void RawMaterialAmount_Up_Click(object sender, RoutedEventArgs e)
        {
            if (int.TryParse(txtRawMaterialAmount.Text, out int value))
                txtRawMaterialAmount.Text = (value + 10).ToString();
        }

        private void RawMaterialAmount_Down_Click(object sender, RoutedEventArgs e)
        {
            if (int.TryParse(txtRawMaterialAmount.Text, out int value) && value > 10)
                txtRawMaterialAmount.Text = (value - 10).ToString();
        }

        private void ProductParam1_Up_Click(object sender, RoutedEventArgs e)
        {
            if (TryParseDecimal(txtProductParam1.Text, out double value))
                txtProductParam1.Text = (value + 0.1).ToString("F1");
        }

        private void ProductParam1_Down_Click(object sender, RoutedEventArgs e)
        {
            if (TryParseDecimal(txtProductParam1.Text, out double value) && value > 0.1)
                txtProductParam1.Text = (value - 0.1).ToString("F1");
        }

        private void ProductParam2_Up_Click(object sender, RoutedEventArgs e)
        {
            if (TryParseDecimal(txtProductParam2.Text, out double value))
                txtProductParam2.Text = (value + 0.1).ToString("F1");
        }

        private void ProductParam2_Down_Click(object sender, RoutedEventArgs e)
        {
            if (TryParseDecimal(txtProductParam2.Text, out double value) && value > 0.1)
                txtProductParam2.Text = (value - 0.1).ToString("F1");
        }

        private void CalculateButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // проверка корректности ввода с учетом точки и запятой
                if (!int.TryParse(txtProductTypeId.Text, out int productId) ||
                    !int.TryParse(txtMaterialTypeId.Text, out int materialId) ||
                    !int.TryParse(txtRawMaterialAmount.Text, out int rawMaterialAmount) ||
                    !TryParseDecimal(txtProductParam1.Text, out double param1) ||
                    !TryParseDecimal(txtProductParam2.Text, out double param2))
                {
                    txtResult.Text = "Ошибка: проверьте корректность введенных данных";
                    txtResult.Foreground = Brushes.Red;
                    return;
                }

                if (param1 <= 0 || param2 <= 0 || rawMaterialAmount <= 0)
                {
                    txtResult.Text = "Ошибка: все параметры должны быть положительными числами";
                    txtResult.Foreground = Brushes.Red;
                    return;
                }

                // проверка существования в БД
                if (!availableProducts.ContainsKey(productId) || !availableMaterials.ContainsKey(materialId))
                {
                    txtResult.Text = "Ошибка: проверьте ID продуктов и материалов";
                    txtResult.Foreground = Brushes.Red;
                    return;
                }

                // вызов расчета
                int result = ProductionCalculator.CalculateProductQuantity(
                    productId, materialId, rawMaterialAmount, param1, param2);

                if (result == -1)
                {
                    txtResult.Text = "Ошибка расчета:\nПроверьте корректность ID\nУбедитесь что данные есть в БД";
                    txtResult.Foreground = Brushes.Red;
                }
                else
                {
                    string productInfo = availableProducts[productId];
                    string materialInfo = availableMaterials[materialId];

                    double efficiency = (double)result / rawMaterialAmount * 100;

                    txtResult.Text = $"Количество продукции: {result} единиц\n\n" +
                        $"Детали расчета:\n" +
                        $"Сырье: {rawMaterialAmount} ед.\n" +
                        $"Продукт: {productInfo}\n" +
                        $"Материал: {materialInfo}\n" +
                        $"Параметр 1: {param1:F1}\n" +
                        $"Параметр 2: {param2:F1}\n\n" +
                        $"Эффективность: {efficiency:F1}%";
                    txtResult.Foreground = Brushes.DarkGreen;
                }
            }
            catch (Exception ex)
            {
                txtResult.Text = $"Ошибка расчета: {ex.Message}";
                txtResult.Foreground = Brushes.Red;
            }
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private bool TryParseDecimal(string text, out double result)
        {
            string normalizedText = text.Replace(',', '.');
            return double.TryParse(normalizedText, System.Globalization.NumberStyles.Any,
                                 System.Globalization.CultureInfo.InvariantCulture, out result);
        }
    }
}