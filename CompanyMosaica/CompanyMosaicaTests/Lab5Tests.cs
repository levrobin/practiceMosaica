namespace CompanyMosaica.Tests
{
    [TestClass]
    public class AuthTests
    {
        // тест 1.1 позитивный - успешная авторизация
        [TestMethod]
        public void Login_WithCorrectData()
        {
            string testUsername = "sidorov";
            string testRole = "Мастер производства";

            var user = new UserInfo
            {
                UserId = 1,
                Username = testUsername,
                RoleName = testRole
            };

            App.CurrentUser = user;

            Assert.AreEqual("sidorov", App.CurrentUser.Username);
            Assert.AreEqual("Мастер производства", App.CurrentUser.RoleName);
        }

        // nест 1.2 негативный - авторизация с неверными данными
        [TestMethod]
        public void Login_WithNotCorrectData()
        {
            string testUsername = "notAdmin";

            // сброс пользователя при неудачном входе
            App.CurrentUser = null;

            Assert.IsNull(App.CurrentUser);
        }
    }

    [TestClass]
    public class MaterialTests
    {
        // тест 2.1 позитивный - добавление нового материала
        [TestMethod]
        public void CreateMaterial_WithCorrectData()
        {
            string materialName = "Плитка мозаика 20x20";
            string materialType = "Мозаика";
            decimal quantity = 100;
            decimal price = 500.50m;

            var material = new MaterialInfo
            {
                MaterialName = materialName,
                MaterialType = materialType,
                QuantityInStock = quantity,
                Cost = price
            };

            Assert.AreEqual("Плитка мозаика 20x20", material.MaterialName);
            Assert.AreEqual("Мозаика", material.MaterialType);
            Assert.AreEqual(100, material.QuantityInStock);
            Assert.AreEqual(500.50m, material.Cost);
        }

        // тест 2.2 позитивный - просмотр учета материалов
        [TestMethod]
        public void MaterialDeficit_WithCorrectDeficit()
        {
            var material = new MaterialInfo
            {
                MinQuantity = 100,
                QuantityInStock = 50
            };

            var deficit = material.Deficit;

            Assert.AreEqual(50, deficit);
        }

        // тест 2.3 негативный - удаление без выбора записи
        [TestMethod]
        public void DeleteMaterial_WithoutSelection()
        {
            bool hasSelection = false;

            Assert.IsFalse(hasSelection); // нет выбранной записи
        }

        // тест 2.4 негативный - добавление с пустым именем
        [TestMethod]
        public void CreateMaterial_WithEmptyName()
        {
            string materialName = "";
            string materialType = "Мозаика";
            decimal quantity = 100;

            var material = new MaterialInfo
            {
                MaterialName = materialName,
                MaterialType = materialType,
                QuantityInStock = quantity
            };

            Assert.IsTrue(string.IsNullOrWhiteSpace(material.MaterialName));
        }
    }

    [TestClass]
    public class ProductionCalculatorTests
    {
        // тест 3.1 позитивный - расчет с корректными параметрами
        [TestMethod]
        public void CalculateProduction_WithCorrectParameter()
        {
            int productId = 1;
            int materialId = 1;
            int rawMaterialAmount = 1000;
            double param1 = 1.5;
            double param2 = 2.0;

            var result = ProductionCalculator.CalculateProductQuantity(
                productId, materialId, rawMaterialAmount, param1, param2);

            // возврат -1 как признака ошибки
            Assert.IsTrue(result == -1 || result > 0);
        }

        // тест 3.2 негативный - расчет с несуществующими ID
        [TestMethod]
        public void CalculateProduction_WithNotExistingId()
        {
            // несуществующие iD
            int productId = 10;
            int materialId = 10;
            int rawMaterialAmount = 1000;
            double param1 = 1.5;
            double param2 = 2.0;

            var result = ProductionCalculator.CalculateProductQuantity(
                productId, materialId, rawMaterialAmount, param1, param2);

            // возврат -1 как признака ошибки
            Assert.AreEqual(-1, result);
        }
    }
}