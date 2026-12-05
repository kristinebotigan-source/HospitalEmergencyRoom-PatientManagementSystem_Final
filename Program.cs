
using System;

namespace MediCareHospitalSystem
{
    internal class Program
    {
        static Patient[] patients = new Patient[100];
        static int patientCount = 0;
        static MyStack doctorHistory = new MyStack(100);
        static MyQueue<Patient> consultationQueue = new MyQueue<Patient>(100);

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
                        ViewPatientRecords();
                        break;

                    case 3:
                        AddToConsultationQueue();
                        break;

                    case 4:
                        Console.WriteLine("Emergency Processing feature is not available yet.");
                        break;

                    case 5:
                        Console.WriteLine("Regular Patient Queue feature is not available yet.");
                        break;

                    case 6:
                        ManageDoctorHistory();
                        break;

                    case 7:
                        SearchPatientByID();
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
        static void ManageDoctorHistory()
        {
            int choice;

            do
            {
                Console.WriteLine("\n=== DOCTOR ACTION HISTORY ===");
                Console.WriteLine("[1] Add Doctor Action");
                Console.WriteLine("[2] Remove Latest Action");
                Console.WriteLine("[3] View Latest Action");
                Console.WriteLine("[4] Display All Actions");
                Console.WriteLine("[5] Back to Main Menu");

                Console.Write("Enter choice: ");

                if (!int.TryParse(Console.ReadLine(), out choice))
                {
                    Console.WriteLine("Invalid input!");
                    continue;
                }

                switch (choice)
                {
                    case 1:
                        Console.Write("Enter doctor action: ");
                        string action = Console.ReadLine();
                        doctorHistory.Push(action);
                        break;

                    case 2:
                        doctorHistory.Pop();
                        break;

                    case 3:
                        doctorHistory.Peek();
                        break;

                    case 4:
                        doctorHistory.Display();
                        break;

                    case 5:
                        Console.WriteLine("Returning to main menu...");
                        break;

                    default:
                        Console.WriteLine("Invalid choice!");
                        break;
                }

            } while (choice != 5);
        }

        static void ViewPatientRecords()
        {
            Console.WriteLine("\n==================================");
            Console.WriteLine("        PATIENT RECORDS");
            Console.WriteLine("==================================");

            if (patientCount == 0)
            {
                Console.WriteLine("No patient records found.");
                return;
            }

            for (int i = 0; i < patientCount; i++)
            {
                Console.WriteLine("\n------------------------------");
                Console.WriteLine("Patient ID: " + patients[i].PatientID);
                Console.WriteLine("Name: " + patients[i].Name);
                Console.WriteLine("Age: " + patients[i].Age);
                Console.WriteLine("Gender: " + patients[i].Gender);
                Console.WriteLine("Complaint: " + patients[i].Complaint);
                Console.WriteLine("------------------------------");
            }

            Console.WriteLine("\nTotal Patients: " + patientCount);
        }

        static void AddToConsultationQueue()
        {
            Console.WriteLine("\n=== ADD PATIENT TO CONSULTATION QUEUE ===");

            if (patientCount == 0)
            {
                Console.WriteLine("No registered patients found.");
                return;
            }

            Console.Write("Enter Patient ID: ");
            string id = Console.ReadLine() ?? "";

            for (int i = 0; i < patientCount; i++)
            {
                if (patients[i].PatientID == id)
                {
                    bool added = consultationQueue.Enqueue(patients[i]);

                    if (added)
                    {
                        Console.WriteLine("Patient successfully added to consultation queue!");
                        Console.WriteLine("Patient Name: " + patients[i].Name);
                    }

                    return;
                }
            }

            Console.WriteLine("Patient ID not found.");
        }

        static void SearchPatientByID()
        {
            Console.Write("Enter Patient ID: ");
            string id = Console.ReadLine();

            bool found = false;

            for (int i = 0; i < patientCount; i++)
            {
                if (patients[i].PatientID == id)
                {
                    Console.WriteLine("\n=== PATIENT FOUND ===");
                    Console.WriteLine("Patient ID: " + patients[i].PatientID);
                    Console.WriteLine("Name: " + patients[i].Name);
                    Console.WriteLine("Age: " + patients[i].Age);
                    Console.WriteLine("Gender: " + patients[i].Gender);
                    Console.WriteLine("Complaint: " + patients[i].Complaint);

                    found = true;
                    break;
                }
            }

            if (!found)
            {
                Console.WriteLine("Patient ID not found.");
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
}

