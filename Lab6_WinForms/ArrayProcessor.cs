using System;
using System.Linq;

namespace Lab6_WinForms
{
    public class ArrayProcessor
    {
        public int[] Array { get; private set; }

        public ArrayProcessor(int size)
        {
            CreateArray(size);
        }

        public void CreateArray(int size)
        {
            if (size <= 0)
            {
                throw new ArgumentException("Array size must be positive.", nameof(size));
            }
            Array = new int[size];
        }

        public void GenerateRandomValues(int min = 1, int max = 100)
        {
            Random random = new Random();
            for (int i = 0; i < Array.Length; i++)
            {
                Array[i] = random.Next(min, max);
            }
        }

        public void Sort()
        {
            System.Array.Sort(Array);
        }

        public int FindMax(out int index)
        {
            int max = Array[0];
            index = 0;
            for (int i = 1; i < Array.Length; i++)
            {
                if (Array[i] > max)
                {
                    max = Array[i];
                    index = i;
                }
            }
            return max;
        }

        public int FindMin(out int index)
        {
            int min = Array[0];
            index = 0;
            for (int i = 1; i < Array.Length; i++)
            {
                if (Array[i] < min)
                {
                    min = Array[i];
                    index = i;
                }
            }
            return min;
        }

        public double CalculateAverage()
        {
            return Array.Average();
        }
    }
}
