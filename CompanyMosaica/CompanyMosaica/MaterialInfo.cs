    namespace CompanyMosaica
    {
        public class MaterialInfo
        {
            public int MaterialID { get; set; }
            public string MaterialName { get; set; }
            public string MaterialType { get; set; }
            public decimal PackageQuantity { get; set; }
            public string UnitOfMeasure { get; set; }
            public decimal Cost { get; set; }
            public decimal QuantityInStock { get; set; }
            public decimal MinQuantity { get; set; }
            public string SupplierName { get; set; }

            // расчетные свойства
            public decimal Deficit
            {
                get
                {
                    decimal deficit = MinQuantity - QuantityInStock;
                    return deficit > 0 ? deficit : 0;
                }
            }

            public int PackagesNeeded
            {
                get
                {
                    if (PackageQuantity <= 0)
                        return 0;

                    decimal quantityNeeded = MinQuantity - QuantityInStock;
                    if (quantityNeeded <= 0)
                        return 0;

                    return (int)Math.Ceiling((double)(quantityNeeded / PackageQuantity));
                }
            }

            public decimal PurchaseVolume
            {
                get
                {
                    return PackagesNeeded * PackageQuantity;
                }
            }

            public decimal BatchCost
            {
                get
                {
                    return Math.Round(PackageQuantity * Cost, 2);
                }
            }
        }
    }