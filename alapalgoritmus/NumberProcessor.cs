using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace alapalgoritmus
{
    internal class NumberProcessor
    {
        private List<int> _numbers;

        public NumberProcessor(List<int> numbers)
        {
            _numbers = numbers.ToList();
        }

        private static int GetSum(System.Collections.Generic.List<int> list)
        {
            int sum;
            return sum = list.Sum();
        }

        private static double GetAverage(System.Collections.Generic.List<int> list)
        {
            double average;
            return average = list.Average();
        }

        private static bool ContainsNumber(int target, System.Collections.Generic.List<int> list)
        {
            foreach (var item in list)
            {
                if (item == target) return true;
            }
            return false;
        }
    }
}
