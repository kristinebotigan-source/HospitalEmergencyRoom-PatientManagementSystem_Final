
using System;

namespace MediCareHospitalSystem
{
    internal class MyPriorityQueue
    {
        private Patient[] patients;
        private int count;

        public MyPriorityQueue(int capacity)
        {
            if (capacity <= 0)
                throw new ArgumentException("Capacity must be greater than zero.");

            patients = new Patient[capacity];
            count = 0;
        }

        public bool Enqueue(Patient patient)
        {
            if (patient == null || count == patients.Length)
                return false;

            int i = count - 1;

            // Priority 1 is highest, followed by 2 and 3.
            while (i >= 0 && patients[i].Priority > patient.Priority)
            {
                patients[i + 1] = patients[i];
                i--;
            }

            patients[i + 1] = patient;
            count++;

            return true;
        }

        public Patient Dequeue()
        {
            if (count == 0)
                return null;

            Patient nextPatient = patients[0];

            for (int i = 0; i < count - 1; i++)
            {
                patients[i] = patients[i + 1];
            }

            count--;
            patients[count] = null;

            return nextPatient;
        }

        public void Display()
        {
            if (count == 0)
            {
                Console.WriteLine("No emergency patients waiting.");
                return;
            }

            foreach (Patient patient in patients)
            {
                if (patient != null)
                {
                    Console.WriteLine(
                        patient.PatientID + " - " +
                        patient.Name + " - Priority: " +
                        patient.Priority);
                }
            }
        }

        public bool IsEmpty()
        {
            return count == 0;
        }

        public int Count
        {
            get { return count; }
        }
    }
}
