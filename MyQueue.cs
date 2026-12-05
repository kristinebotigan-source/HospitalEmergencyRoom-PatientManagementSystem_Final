
using System;

namespace MediCareHospitalSystem
{
    internal class MyQueue<T>
    {
        private T[] items;
        private int front;
        private int rear;
        private int count;

        public int Count => count;

        public MyQueue(int capacity)
        {
            items = new T[capacity];
            front = 0;
            rear = -1;
            count = 0;
        }

        public bool Enqueue(T item)
        {
            if (count == items.Length)
            {
                Console.WriteLine("Queue is full!");
                return false;
            }

            rear = (rear + 1) % items.Length;
            items[rear] = item;
            count++;
            return true;
        }

        public bool Dequeue(out T item)
        {
            if (count == 0)
            {
                item = default(T);
                Console.WriteLine("Queue is empty!");
                return false;
            }

            item = items[front];
            front = (front + 1) % items.Length;
            count--;
            return true;
        }

        public void Display()
        {
            if (count == 0)
            {
                Console.WriteLine("Consultation queue is empty!");
                return;
            }

            Console.WriteLine("\n=== CONSULTATION QUEUE ===");

            for (int i = 0; i < count; i++)
            {
                int index = (front + i) % items.Length;
                Console.WriteLine(items[index]);
            }
        }




        public bool IsEmpty()
        {
            return count == 0;
        }

    }
}
