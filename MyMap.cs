using System;

namespace MediCareHospitalSystem
{
    internal class MyMap
    {
        private string[] keys;
        private Patient[] values;
        private bool[] occupied;
        private int count;

        public MyMap(int capacity)
        {
            if (capacity <= 0)
                throw new ArgumentException("Capacity must be greater than zero.");

            keys = new string[capacity];
            values = new Patient[capacity];
            occupied = new bool[capacity];
            count = 0;
        }

        private int GetIndex(string key)
        {
            int hash = key.GetHashCode() & 0x7fffffff;
            return hash % keys.Length;
        }

        public bool Add(string key, Patient value)
        {
            if (string.IsNullOrWhiteSpace(key) || value == null)
                return false;

            int start = GetIndex(key);

            // Linear probing handles collisions.
            for (int i = 0; i < keys.Length; i++)
            {
                int index = (start + i) % keys.Length;

                if (!occupied[index])
                {
                    keys[index] = key;
                    values[index] = value;
                    occupied[index] = true;
                    count++;
                    return true;
                }

                if (keys[index] == key)
                    return false;
            }

            return false;
        }

        public Patient Get(string key)
        {
            if (string.IsNullOrWhiteSpace(key))
                return null;

            int start = GetIndex(key);

            for (int i = 0; i < keys.Length; i++)
            {
                int index = (start + i) % keys.Length;

                if (!occupied[index])
                    return null;

                if (keys[index] == key)
                    return values[index];
            }

            return null;
        }

        public void DisplayAll()
        {
            if (count == 0)
            {
                Console.WriteLine("No patient records found.");
                return;
            }

            for (int i = 0; i < keys.Length; i++)
            {
                if (occupied[i])
                {
                    Console.WriteLine("------------------------------");
                    Console.WriteLine("Patient ID: " + keys[i]);
                    Console.WriteLine("Name: " + values[i].Name);
                    Console.WriteLine("Age: " + values[i].Age);
                    Console.WriteLine("Gender: " + values[i].Gender);
                    Console.WriteLine("Medical History: " + values[i].Complaint);
                }
            }

            Console.WriteLine("------------------------------");
            Console.WriteLine("Total Records: " + count);
        }

        public int Count
        {
            get { return count; }
        }
    }
}
