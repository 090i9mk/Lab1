using System;
using System.Collections.Generic;

namespace HouseholdAppliances
{
    class Program
    {
        static void TestVirtualFunction()
        {
            HouseholdAppliance ptr;

            // Создание объекта базового класса
            HouseholdAppliance ha = new HouseholdAppliance("General Electric", 199.99);
            ptr = ha;
            Console.WriteLine("\n=== Testing virtual function (Base class) ===");
            ptr.PrintInfo();

            // Создание объекта производного класса
            WashingMachine wm = new WashingMachine("Bosch", 599.99, 8, 1200, true);
            ptr = wm;
            Console.WriteLine("\n=== Testing virtual function (Derived class) ===");
            ptr.PrintInfo();
        }

        static void Main()
        {
            TestVirtualFunction();

            List<HouseholdAppliance> appliances = new List<HouseholdAppliance>();
            int choice;

            do
            {
                Console.WriteLine("\n=== Main Menu ===");
                Console.WriteLine("1. Add Household Appliance");
                Console.WriteLine("2. Add Washing Machine");
                Console.WriteLine("3. Add Dishwasher");
                Console.WriteLine("4. Print All Appliances");
                Console.WriteLine("0. Exit");
                Console.Write("Enter your choice: ");
                
                if (!int.TryParse(Console.ReadLine(), out choice))
                {
                    Console.WriteLine("Invalid input!");
                    continue;
                }

                switch (choice)
                {
                    case 1:
                        {
                            HouseholdAppliance appliance = new HouseholdAppliance();
                            appliance.Input();
                            appliances.Add(appliance);
                            break;
                        }
                    case 2:
                        {
                            WashingMachine wm = new WashingMachine();
                            wm.Input();
                            appliances.Add(wm);
                            break;
                        }
                    case 3:
                        {
                            Dishwasher dw = new Dishwasher();
                            dw.Input();
                            appliances.Add(dw);
                            break;
                        }
                    case 4:
                        {
                            Console.WriteLine("\n=== List of Appliances ===");
                            int i = 0;
                            foreach (var appliance in appliances)
                            {
                                Console.WriteLine($"{++i} appliance:");
                                appliance.PrintInfo();
                                Console.WriteLine("------------------------");
                            }
                            break;
                        }
                    case 0:
                        Console.WriteLine("Exiting program...");
                        break;
                    default:
                        Console.WriteLine("Invalid choice! Please try again.");
                        break;
                }
            } while (choice != 0);

            appliances.Clear();
        }
    }
}