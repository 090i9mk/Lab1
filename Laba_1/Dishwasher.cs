using System;

namespace HouseholdAppliances
{
    public class Dishwasher : HouseholdAppliance
    {
        private string model;
        private int placeSettings;
        private int waterUsage;
        private bool hasDisplay;

        public Dishwasher() : this("Unknown", 300.0, "Standard", 8, 10, false) { }

        public Dishwasher(string brand, double price, string model, int placeSettings, int waterUsage, bool hasDisplay)
            : base(brand, price)
        {
            this.model = model;
            this.placeSettings = placeSettings;
            this.waterUsage = waterUsage;
            this.hasDisplay = hasDisplay;
            
            // Валидация
            if (string.IsNullOrEmpty(model) || model.Length < 2) this.model = "Standard";
            if (placeSettings < 4 || placeSettings > 16) this.placeSettings = 8;
            if (waterUsage < 8 || waterUsage > 15) this.waterUsage = 10;
        }

        public override void PrintInfo()
        {
            Console.WriteLine("Dishwasher:");
            base.PrintInfo();
            Console.WriteLine($"  Model: {model}");
            Console.WriteLine($"  Place settings: {placeSettings}");
            Console.WriteLine($"  Water usage: {waterUsage} l/cycle");
            Console.WriteLine($"  Has display: {(hasDisplay ? "Yes" : "No")}");
        }

        public override void Input()
        {
            base.Input();

            Console.Write("Enter model: ");
            model = Console.ReadLine();

            
            if (string.IsNullOrEmpty(model) || model.Length < 2) model = "Standard";

            Console.Write("Enter place settings (4-16): ");
            while (!int.TryParse(Console.ReadLine(), out placeSettings) || placeSettings < 4 || placeSettings > 16)
            {
                Console.Write("Invalid input. Enter place settings (4-16): ");
            }

            Console.Write("Enter water usage (8-15 l/cycle): ");
            while (!int.TryParse(Console.ReadLine(), out waterUsage) || waterUsage < 8 || waterUsage > 15)
            {
                Console.Write("Invalid input. Enter water usage (8-15 l/cycle): ");
            }

            Console.Write("Has display? (true/false): ");
            while (!bool.TryParse(Console.ReadLine(), out hasDisplay))
            {
                Console.Write("Invalid input. Enter true or false: ");
            }
        }

        public string Model
        {
            get { return model; }
            set { if (!string.IsNullOrEmpty(value) && value.Length >= 2) model = value; }
        }

        public int PlaceSettings
        {
            get { return placeSettings; }
            set { if (value >= 4 && value <= 16) placeSettings = value; }
        }

        public int WaterUsage
        {
            get { return waterUsage; }
            set { if (value >= 8 && value <= 15) waterUsage = value; }
        }

        public bool HasDisplay
        {
            get { return hasDisplay; }
            set { hasDisplay = value; }
        }
    }
}