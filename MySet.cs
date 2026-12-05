using System;

namespace MediCareHospitalSystem
{
    internal class MySet
    {
        private string[] items;
        private int count;

        public MySet(int capacity)
        {
            if (capacity <= 0)
                throw new ArgumentException("Capacity must be greater than zero.");

            items = new string[capacity];
            count = 0;
        }

        public int Count
        {
            get { return count; }
        }

        public bool Contains(string item)
        {
            if (string.IsNullOrWhiteSpace(item))
                return false;

            for (int i = 0; i < count; i++)
            {
                if (items[i] == item)
                    return true;
            }

            return false;
        }

        public bool Add(string item)
        {
            if (string.IsNullOrWhiteSpace(item) || Contains(item))
                return false;

            if (count == items.Length)
                return false;

            items[count] = item;
            count++;
            return true;
        }

        public bool Remove(string item)
        {
            for (int i = 0; i < count; i++)
            {
                if (items[i] == item)
                {
                    for (int j = i; j < count - 1; j++)
                        items[j] = items[j + 1];

                    count--;
                    items[count] = null;
                    return true;
                }
            }

            return false;
        }

        public void Display()
        {
            if (count == 0)
            {
                Console.WriteLine("Set is empty.");
                return;
            }

            for (int i = 0; i < count; i++)
                Console.WriteLine(items[i]);
        }

        public MySet Union(MySet other)
        {
            MySet result = new MySet(count + other.count + 1);

            for (int i = 0; i < count; i++)
                result.Add(items[i]);

            for (int i = 0; i < other.count; i++)
                result.Add(other.items[i]);

            return result;
        }

        public MySet Intersection(MySet other)
        {
            MySet result = new MySet(count + 1);

            for (int i = 0; i < count; i++)
            {
                if (other.Contains(items[i]))
                    result.Add(items[i]);
            }

            return result;
        }

        public MySet Difference(MySet other)
        {
            MySet result = new MySet(count + 1);

            for (int i = 0; i < count; i++)
            {
                if (!other.Contains(items[i]))
                    result.Add(items[i]);
            }

            return result;
        }
    }
}
