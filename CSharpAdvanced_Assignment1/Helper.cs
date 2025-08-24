using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharpAdvanced_Assignment1
{
    public static class Helper
    {
        public static void reverse(ArrayList? list)
        {
            if (list?.Count <= 0 || list is null)
                throw new Exception("List is empty");

            int left = 0;
            int right = list.Count - 1;
            while (left < right)
            {
                swap(list, left, right);
                left++;
                right--;
            }
        }

        private static void swap(ArrayList list, int i, int j)
        {
            object? temp = list[i];
            list[i] = list[j];
            list[j] = temp;
        }

        public static List<int> getEvenNumbers(List<int> numbers)
        {
            return numbers.Where(l => l % 2 == 0).ToList();
        }
    }
}
