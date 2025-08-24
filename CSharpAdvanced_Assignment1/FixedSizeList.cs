using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharpAdvanced_Assignment1
{
    internal class FixedSizeList<T> : IEnumerable<T>
    {
        private int size = 0;
        private readonly int capacity;
        private T[] list;

        public FixedSizeList(int capacity)
        {
            this.capacity = capacity;
            list = new T[capacity];
        }

        

        public void Add(T item)
        {
            if (size == capacity)
                throw new IndexOutOfRangeException();

            list[size++] = item;
        }

        public int Capacity => this.capacity;
        public int Size => size;
        public int IndexOf(T item)
        {
            for(int i = 0; i < size; i++)
            {
                if (list[i] != null && list[i]!.Equals(item))
                    return i;
            }

            return -1;
        }

        public T ElementAt(int index)
        {
            if (index > size || index < 0) throw new IndexOutOfRangeException();

            return list[index];
        }



        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
        

        public IEnumerator<T> GetEnumerator()
        {
            for(int i = 0; i < size; i++)
            {
                yield return list[i];
            }
        }
    }
}
