
using System;

namespace MediCareHospitalSystem
{
    internal class Program
    {
        static Patient[] patients = new Patient[100];
        static int patientCount = 0;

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
                        RegisterPatient();
                        break;

                    case 2:
                        Console.WriteLine("Patient Records feature is not available yet.");
                        break;

                    case 3:
                        Console.WriteLine("Consultation Queue feature is not available yet.");
                        break;

                    case 4:
                        Console.WriteLine("Emergency Processing feature is not available yet.");
                        break;

                    case 5:
                        Console.WriteLine("Regular Patient Queue feature is not available yet.");
                        break;

                    case 6:
                        Console.WriteLine("Doctor Action History feature is not available yet.");
                        break;

                    case 7:
                        Console.WriteLine("Search Patient feature is not available yet.");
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

        static void RegisterPatient()
        {
            Console.Clear();

            Console.WriteLine("========================================");
            Console.WriteLine("          PATIENT REGISTRATION");
            Console.WriteLine("========================================");

            if (patientCount >= patients.Length)
            {
                Console.WriteLine("Patient storage is full!");
                return;
            }

            Console.Write("Enter Patient ID: ");
            string id = Console.ReadLine() ?? "";

            if (string.IsNullOrWhiteSpace(id))
            {
                Console.WriteLine("Patient ID cannot be empty!");
                return;
            }

            Console.Write("Enter Patient Name: ");
            string name = Console.ReadLine() ?? "";

            if (string.IsNullOrWhiteSpace(name))
            {
                Console.WriteLine("Patient name cannot be empty!");
                return;
            }

            Console.Write("Enter Age: ");

            if (!int.TryParse(Console.ReadLine(), out int age) || age <= 0)
            {
                Console.WriteLine("Please enter a valid age.");
                return;
            }

            Console.Write("Enter Gender: ");
            string gender = Console.ReadLine() ?? "";

            if (string.IsNullOrWhiteSpace(gender))
            {
                Console.WriteLine("Gender cannot be empty!");
                return;
            }

            Console.Write("Enter Illness or Complaint: ");
            string complaint = Console.ReadLine() ?? "";

            if (string.IsNullOrWhiteSpace(complaint))
            {
                Console.WriteLine("Complaint cannot be empty!");
                return;
            }

            Patient newPatient = new Patient(id, name, age, gender, complaint);

            patients[patientCount] = newPatient;
            patientCount++;

            Console.WriteLine("\n========================================");
            Console.WriteLine("     PATIENT REGISTERED SUCCESSFULLY!");
            Console.WriteLine("========================================");
            Console.WriteLine("Patient ID: " + id);
            Console.WriteLine("Patient Name: " + name);
            Console.WriteLine("Age: " + age);
            Console.WriteLine("Gender: " + gender);
            Console.WriteLine("Complaint: " + complaint);
            Console.WriteLine("========================================");
        }
    }

    class Patient
    {
        public string PatientID { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }
        public string Gender { get; set; }
        public string Complaint { get; set; }

        public Patient(string patientID, string name, int age,
                       string gender, string complaint)
        {
            PatientID = patientID;
            Name = name;
            Age = age;
            Gender = gender;
            Complaint = complaint;
        }
    }
}
