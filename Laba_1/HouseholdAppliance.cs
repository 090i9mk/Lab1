using System;

namespace HouseholdAppliances
{
    public class HouseholdAppliance
    {
        private string brand;
        private double price;

        public HouseholdAppliance() : this("Unknown", 300.0) { }

        public HouseholdAppliance(string brand, double price)
        {
            this.brand = brand;
            this.price = price;
            
            // Валидация
            if (string.IsNullOrEmpty(brand) || brand.Length < 2)
                this.brand = "Unknown";
            if (price <= 0)
                this.price = 300.0;
        }

        public virtual void PrintInfo()
        {
            Console.WriteLine("Household Appliance:");
            Console.WriteLine($"  Brand: {brand}");
            Console.WriteLine($"  Price: ${price:F2}");
        }

        public virtual void Input()
        {
            Console.Write("Enter brand: ");
            brand = Console.ReadLine();

            if (string.IsNullOrEmpty(brand) || brand.Length < 2)
                brand = "Unknown";

            Console.Write("Enter price ($): ");
            while (!double.TryParse(Console.ReadLine(), out price) || price <= 0)
            {
                Console.Write("Invalid input. Price must be positive. Try again: $");
            }
        }

        public string Brand
        {
            get { return brand; }
            set { if (!string.IsNullOrEmpty(value) && value.Length >= 2) brand = value; }
        }

        public double Price
        {
            get { return price; }
            set { if (value > 0) price = value; }
        }
    }
}