
namespace MediCareHospitalSystem
{
    internal class Patient
    {
        public string PatientID { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }
        public string Gender { get; set; }
        public string Complaint { get; set; }

        // Added Priority Property
        public int Priority { get; set; }

        public Patient(string patientID, string name, int age,
            string gender, string complaint, int priority)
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
                   " | Name: " + Name;
        }
    }
}
