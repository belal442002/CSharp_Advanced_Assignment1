using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace CSharpAdvanced_Assignment1
{
    internal class Range<T> where T : IComparable<T>, INumber<T>
    {
        private readonly T min;
        private readonly T max;
        public Range(T min, T max)
        {
            this.min = min;
            this.max = max;
        }

        public bool isInRange(T val)
        {
            return (val.CompareTo(min) == 1) && (val.CompareTo(max) == -1); 
        }

        public T length() 
        {
            return max - min;
        }
    }
}
