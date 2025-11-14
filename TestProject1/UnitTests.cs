using HouseholdAppliances;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;

namespace HouseholdAppliancesTest
{
    [TestClass]
    public class HouseholdApplianceTest
    {
        [TestMethod]
        public void EmptyConstructorTest()
        {
            // Исходные данные
            string brandExpected = "Unknown";
            double priceExpected = 300.0;

            HouseholdAppliance actual = new HouseholdAppliance();

            Assert.AreEqual(brandExpected, actual.Brand);
            Assert.AreEqual(priceExpected, actual.Price);
        }

        [TestMethod]
        public void ConstructorWithParametersTest()
        {
            string brandExpected = "Samsung";
            double priceExpected = 499.99;

            HouseholdAppliance actual = new HouseholdAppliance("Samsung", 499.99);

            Assert.AreEqual(brandExpected, actual.Brand);
            Assert.AreEqual(priceExpected, actual.Price);
        }

        [TestMethod]
        public void ConstructorWithInvalidBrand_SetsDefaultBrand()
        {
            HouseholdAppliance actual = new HouseholdAppliance("A", 499.99);

            Assert.AreEqual("Unknown", actual.Brand);
        }

        [TestMethod]
        public void ConstructorWithInvalidPrice_SetsDefaultPrice()
        {
            HouseholdAppliance actual = new HouseholdAppliance("Samsung", -100);

            Assert.AreEqual(300.0, actual.Price);
        }

        [TestMethod]
        public void PropertyBrandTest()
        {
            HouseholdAppliance actual = new HouseholdAppliance();
            string expected = "LG";

            actual.Brand = expected;

            Assert.AreEqual(expected, actual.Brand);
        }

        [TestMethod]
        public void PropertyBrand_WithInvalidValue_DoesNotChange()
        {
            HouseholdAppliance actual = new HouseholdAppliance();
            actual.Brand = "ValidBrand";

            actual.Brand = "A"; // Не должно измениться

            Assert.AreEqual("ValidBrand", actual.Brand);
        }

        [TestMethod]
        public void PropertyPriceTest()
        {
            HouseholdAppliance actual = new HouseholdAppliance();
            double expected = 399.99;

            actual.Price = expected;

            Assert.AreEqual(expected, actual.Price);
        }

        [TestMethod]
        public void PropertyPrice_WithInvalidValue_DoesNotChange()
        {
            HouseholdAppliance actual = new HouseholdAppliance();
            actual.Price = 399.99;

            actual.Price = -100; // Не должно измениться

            Assert.AreEqual(399.99, actual.Price);
        }
    }

    [TestClass]
    public class WashingMachineTest
    {
        [TestMethod]
        public void EmptyConstructorWashingMachineTest()
        {
            string brandExpected = "Unknown";
            double priceExpected = 300.0;
            int capacityExpected = 7;
            int spinSpeedExpected = 1000;
            bool hasDryerExpected = false;

            WashingMachine actual = new WashingMachine();

            Assert.AreEqual(brandExpected, actual.Brand);
            Assert.AreEqual(priceExpected, actual.Price);
            Assert.AreEqual(capacityExpected, actual.Capacity);
            Assert.AreEqual(spinSpeedExpected, actual.SpinSpeed);
            Assert.AreEqual(hasDryerExpected, actual.HasDryer);
        }

        [TestMethod]
        public void ConstructorWithParametersWashingMachineTest()
        {
            string brandExpected = "Bosch";
            double priceExpected = 599.99;
            int capacityExpected = 8;
            int spinSpeedExpected = 1200;
            bool hasDryerExpected = true;

            WashingMachine actual = new WashingMachine("Bosch", 599.99, 8, 1200, true);

            Assert.AreEqual(brandExpected, actual.Brand);
            Assert.AreEqual(priceExpected, actual.Price);
            Assert.AreEqual(capacityExpected, actual.Capacity);
            Assert.AreEqual(spinSpeedExpected, actual.SpinSpeed);
            Assert.AreEqual(hasDryerExpected, actual.HasDryer);
        }

        [TestMethod]
        public void ConstructorWithInvalidCapacity_SetsDefaultCapacity()
        {
            WashingMachine actual = new WashingMachine("Bosch", 599.99, 3, 1200, true);

            Assert.AreEqual(7, actual.Capacity);
        }

        [TestMethod]
        public void ConstructorWithInvalidSpinSpeed_SetsDefaultSpinSpeed()
        {
            WashingMachine actual = new WashingMachine("Bosch", 599.99, 8, 500, true);

            Assert.AreEqual(1000, actual.SpinSpeed);
        }

        [TestMethod]
        public void PropertyCapacityTest()
        {
            WashingMachine actual = new WashingMachine();
            int expected = 8;

            actual.Capacity = expected;

            Assert.AreEqual(expected, actual.Capacity);
        }

        [TestMethod]
        public void PropertyCapacity_WithInvalidValue_DoesNotChange()
        {
            WashingMachine actual = new WashingMachine();
            actual.Capacity = 8;

            actual.Capacity = 3; // Не должно измениться

            Assert.AreEqual(8, actual.Capacity);
        }

        [TestMethod]
        public void PropertySpinSpeedTest()
        {
            WashingMachine actual = new WashingMachine();
            int expected = 1200;

            actual.SpinSpeed = expected;

            Assert.AreEqual(expected, actual.SpinSpeed);
        }

        [TestMethod]
        public void PropertySpinSpeed_WithInvalidValue_DoesNotChange()
        {
            WashingMachine actual = new WashingMachine();
            actual.SpinSpeed = 1200;

            actual.SpinSpeed = 500; // Не должно измениться

            Assert.AreEqual(1200, actual.SpinSpeed);
        }

        [TestMethod]
        public void PropertyHasDryerTest()
        {
            WashingMachine actual = new WashingMachine();
            bool expected = true;

            actual.HasDryer = expected;

            Assert.AreEqual(expected, actual.HasDryer);
        }
    }

    [TestClass]
    public class DishwasherTest
    {
        [TestMethod]
        public void EmptyConstructorDishwasherTest()
        {
            string brandExpected = "Unknown";
            double priceExpected = 300.0;
            string modelExpected = "Standard";
            int placeSettingsExpected = 8;
            int waterUsageExpected = 10;
            bool hasDisplayExpected = false;

            Dishwasher actual = new Dishwasher();

            Assert.AreEqual(brandExpected, actual.Brand);
            Assert.AreEqual(priceExpected, actual.Price);
            Assert.AreEqual(modelExpected, actual.Model);
            Assert.AreEqual(placeSettingsExpected, actual.PlaceSettings);
            Assert.AreEqual(waterUsageExpected, actual.WaterUsage);
            Assert.AreEqual(hasDisplayExpected, actual.HasDisplay);
        }

        [TestMethod]
        public void ConstructorWithParametersDishwasherTest()
        {
            string brandExpected = "Whirlpool";
            double priceExpected = 449.99;
            string modelExpected = "Premium";
            int placeSettingsExpected = 12;
            int waterUsageExpected = 8;
            bool hasDisplayExpected = true;

            Dishwasher actual = new Dishwasher("Whirlpool", 449.99, "Premium", 12, 8, true);

            Assert.AreEqual(brandExpected, actual.Brand);
            Assert.AreEqual(priceExpected, actual.Price);
            Assert.AreEqual(modelExpected, actual.Model);
            Assert.AreEqual(placeSettingsExpected, actual.PlaceSettings);
            Assert.AreEqual(waterUsageExpected, actual.WaterUsage);
            Assert.AreEqual(hasDisplayExpected, actual.HasDisplay);
        }

        [TestMethod]
        public void ConstructorWithInvalidModel_SetsDefaultModel()
        {
            Dishwasher actual = new Dishwasher("Whirlpool", 449.99, "A", 12, 8, true);

            Assert.AreEqual("Standard", actual.Model);
        }

        [TestMethod]
        public void ConstructorWithInvalidPlaceSettings_SetsDefaultPlaceSettings()
        {
            Dishwasher actual = new Dishwasher("Whirlpool", 449.99, "Premium", 3, 8, true);

            Assert.AreEqual(8, actual.PlaceSettings);
        }

        [TestMethod]
        public void PropertyModelTest()
        {
            Dishwasher actual = new Dishwasher();
            string expected = "Premium";

            actual.Model = expected;

            Assert.AreEqual(expected, actual.Model);
        }

        [TestMethod]
        public void PropertyModel_WithInvalidValue_DoesNotChange()
        {
            Dishwasher actual = new Dishwasher();
            actual.Model = "Premium";

            actual.Model = "A"; // Не должно измениться

            Assert.AreEqual("Premium", actual.Model);
        }

        [TestMethod]
        public void PropertyPlaceSettingsTest()
        {
            Dishwasher actual = new Dishwasher();
            int expected = 12;

            actual.PlaceSettings = expected;

            Assert.AreEqual(expected, actual.PlaceSettings);
        }

        [TestMethod]
        public void PropertyPlaceSettings_WithInvalidValue_DoesNotChange()
        {
            Dishwasher actual = new Dishwasher();
            actual.PlaceSettings = 12;

            actual.PlaceSettings = 3; // Не должно измениться

            Assert.AreEqual(12, actual.PlaceSettings);
        }

        [TestMethod]
        public void PropertyWaterUsageTest()
        {
            Dishwasher actual = new Dishwasher();
            int expected = 9;

            actual.WaterUsage = expected;

            Assert.AreEqual(expected, actual.WaterUsage);
        }

        [TestMethod]
        public void PropertyWaterUsage_WithInvalidValue_DoesNotChange()
        {
            Dishwasher actual = new Dishwasher();
            actual.WaterUsage = 9;

            actual.WaterUsage = 5; // Не должно измениться

            Assert.AreEqual(9, actual.WaterUsage);
        }

        [TestMethod]
        public void PropertyHasDisplayTest()
        {
            Dishwasher actual = new Dishwasher();
            bool expected = true;

            actual.HasDisplay = expected;

            Assert.AreEqual(expected, actual.HasDisplay);
        }
    }
}
