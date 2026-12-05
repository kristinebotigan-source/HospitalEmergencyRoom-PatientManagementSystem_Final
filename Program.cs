
using System;

namespace MediCareHospitalSystem
{
    internal class Program
    {
        static Patient[] patients = new Patient[100];
        static MySet medicalIDs = new MySet(100);
        static MyMap patientMap = new MyMap(211);
        static int patientCount = 0;

        static MyStack doctorHistory = new MyStack(100);
        static MyQueue<Patient> consultationQueue = new MyQueue<Patient>(100);
        static MyPriorityQueue emergencyQueue = new MyPriorityQueue(100);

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
                Console.WriteLine("[4] Process Next Patient");
                Console.WriteLine("[5] View Regular Patient Queue");
                Console.WriteLine("[6] View Doctor Action History");
                Console.WriteLine("[7] Search Patient by ID");
                Console.WriteLine("[8] Add Emergency Patient");
                Console.WriteLine("[9] Process Emergency Patient");
                Console.WriteLine("[10] Set Operations");
                Console.WriteLine("[11] Exit");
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
                        ProcessNextPatient();
                        break;

                    case 5:
                        Console.WriteLine("\n=== REGULAR PATIENT QUEUE ===");
                        consultationQueue.Display();
                        break;

                    case 6:
                        ManageDoctorHistory();
                        break;

                    case 7:
                        SearchPatientByID();
                        break;

                    case 8:
                        AddEmergencyPatient();
                        break;

                    case 9:
                        ProcessEmergencyPatient();
                        break;

                    case 10:
                        ManageSetOperations();
                        break;

                    case 11:
                        Console.WriteLine("Thank you for using MediCare!");
                        break;

                    default:
                        Console.WriteLine("Invalid choice!");
                        break;
                }

                if (choice != 11)
                {
                    Console.WriteLine("\nPress any key to continue...");
                    Console.ReadKey();
                }

            } while (choice != 11);
        }

        // PATIENT REGISTRATION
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

            if (medicalIDs.Contains(id) || patientMap.Get(id) != null)
            {
                Console.WriteLine("Patient ID already exists!");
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

            Console.Write("Enter Priority (1 = Highest, 2 = Medium, 3 = Lowest): ");

            if (!int.TryParse(Console.ReadLine(), out int priority) ||
                priority < 1 || priority > 3)
            {
                Console.WriteLine("Please enter priority 1, 2, or 3.");
                return;
            }

            Patient newPatient = new Patient(
                id, name, age, gender, complaint, priority);

            if (!patientMap.Add(id, newPatient))
            {
                Console.WriteLine("Unable to save patient record.");
                return;
            }

            if (!medicalIDs.Add(id))
            {
                Console.WriteLine("Unable to save unique patient ID.");
                return;
            }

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
            Console.WriteLine("Priority: " + priority);
            Console.WriteLine("========================================");
        }

        // VIEW PATIENT RECORDS
        static void ViewPatientRecords()
        {
            Console.WriteLine("\n==================================");
            Console.WriteLine("        PATIENT RECORDS");
            Console.WriteLine("==================================");

            patientMap.DisplayAll();
        }

        // SEARCH PATIENT
        static void SearchPatientByID()
        {
            Console.Write("Enter Patient ID: ");
            string id = Console.ReadLine() ?? "";

            Patient patient = patientMap.Get(id);

            if (patient == null)
            {
                Console.WriteLine("Patient ID not found.");
                return;
            }

            Console.WriteLine("\nPatient found!");
            Console.WriteLine("Patient ID: " + patient.PatientID);
            Console.WriteLine("Name: " + patient.Name);
            Console.WriteLine("Age: " + patient.Age);
            Console.WriteLine("Gender: " + patient.Gender);
            Console.WriteLine("Medical History: " + patient.Complaint);
            Console.WriteLine("Priority: " + patient.Priority);
        }

        // ADD TO CONSULTATION QUEUE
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

            Patient patient = patientMap.Get(id);

            if (patient == null)
            {
                Console.WriteLine("Patient ID not found.");
                return;
            }

            bool added = consultationQueue.Enqueue(patient);

            if (added)
                Console.WriteLine("Patient successfully added to consultation queue!");
            else
                Console.WriteLine("Consultation queue is full or patient is invalid.");
        }

        // PROCESS NEXT CONSULTATION PATIENT
        static void ProcessNextPatient()
        {
            Console.WriteLine("\n=== PROCESS NEXT PATIENT ===");

            if (consultationQueue.Dequeue(out Patient patient))
            {
                Console.WriteLine("Patient successfully processed!");
                Console.WriteLine("Patient ID: " + patient.PatientID);
                Console.WriteLine("Patient Name: " + patient.Name);
            }
            else
            {
                Console.WriteLine("No patients waiting in the queue.");
            }
        }

        // DOCTOR ACTION HISTORY
        static void ManageDoctorHistory()
        {
            int choice = 0;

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
                        string action = Console.ReadLine() ?? "";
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

        // ADD EMERGENCY PATIENT
        static void AddEmergencyPatient()
        {
            Console.WriteLine("\n=== ADD EMERGENCY PATIENT ===");

            Console.Write("Enter Patient ID: ");
            string id = Console.ReadLine() ?? "";

            Patient patient = patientMap.Get(id);

            if (patient == null)
            {
                Console.WriteLine("Patient ID not found.");
                return;
            }

            if (emergencyQueue.Enqueue(patient))
            {
                Console.WriteLine("Emergency patient added successfully!");
                Console.WriteLine("Patient Name: " + patient.Name);
                Console.WriteLine("Priority: " + patient.Priority);
            }
            else
            {
                Console.WriteLine("Emergency queue is full.");
            }
        }

        // PROCESS EMERGENCY PATIENT
        static void ProcessEmergencyPatient()
        {
            Console.WriteLine("\n=== PROCESS EMERGENCY PATIENT ===");

            Patient patient = emergencyQueue.Dequeue();

            if (patient == null)
            {
                Console.WriteLine("No emergency patients waiting.");
                return;
            }

            Console.WriteLine("Emergency patient successfully processed!");
            Console.WriteLine("Patient ID: " + patient.PatientID);
            Console.WriteLine("Patient Name: " + patient.Name);
            Console.WriteLine("Priority: " + patient.Priority);
        }

        // SET OPERATIONS
        static void ManageSetOperations()
        {
            Console.WriteLine("\n=== PATIENT ID SET OPERATIONS ===");
            Console.WriteLine("Registered Patient IDs:");
            medicalIDs.Display();

            Console.WriteLine("\nCreate another set for comparison.");
            Console.Write("How many IDs do you want to enter? ");

            if (!int.TryParse(Console.ReadLine(), out int number) ||
                number < 0 || number > 100)
            {
                Console.WriteLine("Invalid number.");
                return;
            }

            MySet otherSet = new MySet(100);

            for (int i = 0; i < number; i++)
            {
                Console.Write("Enter ID " + (i + 1) + ": ");
                string id = Console.ReadLine() ?? "";

                if (!otherSet.Add(id))
                    Console.WriteLine("Invalid or duplicate ID. It was not added.");
            }

            Console.WriteLine("\n=== CHOOSE SET OPERATION ===");
            Console.WriteLine("[1] Union");
            Console.WriteLine("[2] Intersection");
            Console.WriteLine("[3] Difference");
            Console.Write("Enter choice: ");

            if (!int.TryParse(Console.ReadLine(), out int operation))
            {
                Console.WriteLine("Invalid choice.");
                return;
            }

            MySet result;

            switch (operation)
            {
                case 1:
                    result = medicalIDs.Union(otherSet);
                    Console.WriteLine("\nUNION RESULT:");
                    break;

                case 2:
                    result = medicalIDs.Intersection(otherSet);
                    Console.WriteLine("\nINTERSECTION RESULT:");
                    break;

                case 3:
                    result = medicalIDs.Difference(otherSet);
                    Console.WriteLine("\nDIFFERENCE RESULT:");
                    break;

                default:
                    Console.WriteLine("Invalid set operation.");
                    return;
            }

            result.Display();
        }
    }

    // PATIENT CLASS
    internal class Patient
    {
        public string PatientID { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }
        public string Gender { get; set; }
        public string Complaint { get; set; }
        public int Priority { get; set; }

        public Patient(
            string patientID,
            string name,
            int age,
            string gender,
            string complaint,
            int priority)
        {
            PatientID = patientID;
            Name = name;
            Age = age;
            Gender = gender;
            Complaint = complaint;
            Priority = priority;
        }

        public override string ToString()
        {
            return "Patient ID: " + PatientID +
                   " | Name: " + Name +
                   " | Priority: " + Priority;
        }
    }
}
