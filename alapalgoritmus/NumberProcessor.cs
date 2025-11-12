using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace alapalgoritmus
{
    internal class NumberProcessor
    {
        private List<int> numbers;

        public NumberProcessor(List<int> numbers)
        {
            this.numbers = numbers;
        }

        public List<int> GetNumbers()
        {
            return numbers;
        }

        public int GetSum()
        {
            return numbers.Sum();
        }

        public double GetAverage()
        {
            return numbers.Average();
        }

        public bool ContainsNumber(int target)
        {
            return numbers.Contains(target);
        }

        public void BubbleSort()
        {
            for (int i = 0; i < numbers.Count - 1; i++)
            {
                for (int j = 0; j < numbers.Count - i - 1; j++)
                {
                    if (numbers[j] > numbers[j + 1])
                    {
                        int temp = numbers[j];
                        numbers[j] = numbers[j + 1];
                        numbers[j + 1] = temp;
                    }
                }
            }
        }
    }
}
