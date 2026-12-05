
using System;

namespace MediCareHospitalSystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int choice;

            do
            {
                Console.Clear();

                Console.WriteLine("========================================");
                Console.WriteLine("       MEDICARE HOSPITAL SYSTEM");
                Console.WriteLine("========================================");
                Console.WriteLine("[1] Register New Patient");
                Console.WriteLine("[2] View Patient Records");
                Console.WriteLine("[3] Add Patient to Consultation Queue");
                Console.WriteLine("[4] Process Emergency Patient");
                Console.WriteLine("[5] View Regular Patient Queue");
                Console.WriteLine("[6] View Doctor Action History");
                Console.WriteLine("[7] Search Patient by ID");
                Console.WriteLine("[8] Exit");
                Console.WriteLine("========================================");

                Console.Write("Enter your choice: ");

                if (!int.TryParse(Console.ReadLine(), out choice))
                {
                    Console.WriteLine("Invalid input! Please enter a number.");
                    Console.ReadKey();
                    continue;
                }

                switch (choice)
                {
                    case 1:
                        Console.WriteLine("Patient Registration");
                        break;

                    case 2:
                        Console.WriteLine("Patient Records");
                        break;

                    case 3:
                        Console.WriteLine("Consultation Queue");
                        break;

                    case 4:
                        Console.WriteLine("Emergency Patient Processing");
                        break;

                    case 5:
                        Console.WriteLine("Regular Patient Queue");
                        break;

                    case 6:
                        Console.WriteLine("Doctor Action History");
                        break;

                    case 7:
                        Console.WriteLine("Search Patient by ID");
                        break;

                    case 8:
                        Console.WriteLine("Thank you for using MediCare!");
                        break;

                    default:
                        Console.WriteLine("Invalid choice! Please try again.");
                        break;
                }

                if (choice != 8)
                {
                    Console.WriteLine("\nPress any key to continue...");
                    Console.ReadKey();
                }

            } while (choice != 8);
        }
    }
}
