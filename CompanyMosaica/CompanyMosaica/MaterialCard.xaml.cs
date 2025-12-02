using System.Windows.Controls;

namespace CompanyMosaica
{
    public partial class MaterialCard : UserControl
    {
        public MaterialCard()
        {
            InitializeComponent();
        }
        public void SetMaterial(MaterialInfo material)
        {
            if (material == null) return;

            txtHeader.Text = $"{material.MaterialType} | {material.MaterialName}";
            txtMinQuantity.Text = $"Минимальное количество: {material.MinQuantity} {material.UnitOfMeasure}";
            txtStockQuantity.Text = $"Количество на складе: {material.QuantityInStock} {material.UnitOfMeasure}";
            txtPrice.Text = $"Цена: {material.Cost:F2} р / Единица измерения: {material.UnitOfMeasure}";
            txtBatchCost.Text = $"Стоимость партии ({material.PackageQuantity} {material.UnitOfMeasure}): {material.BatchCost:F2} р";
        }
    }
}