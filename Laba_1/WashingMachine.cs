using System;
using System.Reflection;

namespace HouseholdAppliances
{
    public class WashingMachine : HouseholdAppliance
    {
        private int capacity;
        private int spinSpeed;
        private bool hasDryer;

        public WashingMachine() : this("Unknown", 300.0, 7, 1000, false) { }

        public WashingMachine(string brand, double price, int capacity, int spinSpeed, bool hasDryer)
            : base(brand, price)
        {
            this.capacity = capacity;
            this.spinSpeed = spinSpeed;
            this.hasDryer = hasDryer;
            
            // Валидация
            if (capacity < 5 || capacity > 12) this.capacity = 7;
            if (spinSpeed < 600 || spinSpeed > 1600) this.spinSpeed = 1000;
        }

        public override void PrintInfo()
        {
            Console.WriteLine("Washing Machine:");
            base.PrintInfo();
            Console.WriteLine($"  Capacity: {capacity} kg");
            Console.WriteLine($"  Spin speed: {spinSpeed} rpm");
            Console.WriteLine($"  Has dryer: {(hasDryer ? "Yes" : "No")}");
        }

        public override void Input()
        {
            base.Input();

            Console.Write("Enter capacity (5-12 kg): ");
            while (!int.TryParse(Console.ReadLine(), out capacity) || capacity < 5 || capacity > 12)
            {
                Console.Write("Invalid input. Enter capacity (5-12 kg): ");
            }

            Console.Write("Enter spin speed (600-1600 rpm): ");
            while (!int.TryParse(Console.ReadLine(), out spinSpeed) || spinSpeed < 600 || spinSpeed > 1600)
            {
                Console.Write("Invalid input. Enter spin speed (600-1600 rpm): ");
            }

            Console.Write("Has dryer? (true/false): ");
            while (!bool.TryParse(Console.ReadLine(), out hasDryer))
            {
                Console.Write("Invalid input. Enter true or false: ");
            }
        }

        
        public int Capacity
        {
            get { return capacity; }
            set { if (value >= 5 && value <= 12) capacity = value; }
        }

        public int SpinSpeed
        {
            get { return spinSpeed; }
            set { if (value >= 600 && value <= 1600) spinSpeed = value; }
        }

        public bool HasDryer
        {
            get { return hasDryer; }
            set { hasDryer = value; }
        }
    }
}