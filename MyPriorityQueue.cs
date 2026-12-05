using System;
using System.Collections.Generic;

namespace MediCareHospitalSystem
{
    internal class MyPriorityQueue
    {
        private List<Patient> patients = new List<Patient>();

        public void Enqueue(Patient patient)
        {
            patients.Add(patient);
        }

        public Patient Dequeue()
        {
            if (patients.Count == 0)
                return null;

            int highestIndex = 0;

            for (int i = 1; i < patients.Count; i++)
            {
                if (patients[i].Priority < patients[highestIndex].Priority)
                {
                    highestIndex = i;
                }
            }

            Patient nextPatient = patients[highestIndex];
            patients.RemoveAt(highestIndex);

            return nextPatient;
        }

        public void Display()
        {
            if (patients.Count == 0)
            {
                Console.WriteLine("No emergency patients waiting.");
                return;
            }

            foreach (Patient patient in patients)
            {
                Console.WriteLine(
                    patient.PatientID + " - " +
                    patient.Name + " - Priority: " +
                    patient.Priority);
            }
        }

        public bool IsEmpty()
        {
            return patients.Count == 0;
        }
    }
}