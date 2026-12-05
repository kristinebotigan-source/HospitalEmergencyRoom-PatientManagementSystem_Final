
using System;

namespace MediCareHospitalSystem
{
    public class MyStack
    {
        private string[] actions;
        private int top;

        public MyStack(int capacity)
        {
            actions = new string[capacity];
            top = -1;
        }

        public void Push(string action)
        {
            if (top == actions.Length - 1)
            {
                Console.WriteLine("Stack is full!");
                return;
            }

            top++;
            actions[top] = action;

            Console.WriteLine("Action added successfully!");
        }

        public void Pop()
        {
            if (top == -1)
            {
                Console.WriteLine("Stack is empty!");
                return;
            }

            Console.WriteLine("Removed: " + actions[top]);
            top--;
        }

        public void Peek()
        {
            if (top == -1)
            {
                Console.WriteLine("No actions recorded.");
                return;
            }

            Console.WriteLine("Latest Action: " + actions[top]);
        }

        public void Display()
        {
            if (top == -1)
            {
                Console.WriteLine("No actions recorded.");
                return;
            }

            Console.WriteLine("\nDOCTOR ACTION HISTORY");

            for (int i = top; i >= 0; i--)
            {
                Console.WriteLine(actions[i]);
            }
        }
    }
}
