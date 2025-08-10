using BasicDataStructures.Models.Interfaces;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BasicDataStructures.Models
{
    internal class ListWrapper<T>: IArray<T>
    {
        protected int Count => Values.Count;
        protected virtual List<T> Values { get; set; }
        public int realloc { get; set; } = 0;
        public string Name { get; set; } = "Массив-обертка над List<T>";

        virtual public int Length => Values.Capacity;

        public ListWrapper()
        {
            Values = new List<T>();
        }

        public ListWrapper(int size = 1)
        {
            Values = new List<T>(size);
        }

        virtual public void Put(T value)
        {
            Values.Add(value);
        }

        virtual public void Put(T value, int index)
        {
            Values.Insert(index, value);
        }
        virtual public T Get(T value, int index)
        {
            if (0 <= index && index < Count)
                return this[index];
            else
                throw new ArgumentOutOfRangeException(nameof(index));
        }

        virtual public T Remove(int index)
        {
            if (0 <= index && index < Count)
            {
                T value = this[index];
                Values.RemoveAt(index);
                return value;
            }
            else
                throw new ArgumentOutOfRangeException(nameof(index));
        }

        virtual public T this[int index]
        {
            get { return Values[index]; }
            set { Values[index] = value; }
        }
    }
}
