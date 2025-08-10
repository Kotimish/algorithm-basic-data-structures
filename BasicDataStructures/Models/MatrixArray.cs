using BasicDataStructures.Models.Interfaces;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BasicDataStructures.Models
{
    /// <summary>
    /// Базовый класс для матричных массивов
    /// </summary>
    internal class MatrixArray<T>: IArray<T>
    {
        const int size = 10;

        protected int Count { get; set; }
        protected virtual T[][] Values { get; set; }
        public int realloc { get; set; } = 0; // количество выделений памяти
        public string Name { get; set; } = "Матричный массив";

        virtual public int Length
        {
            get
            {
                return Values.Length * size;
            }
        }

        public MatrixArray()
        {
            Count = 0;
            Values = new T[1][];
            Values[0] = new T[size];
        }

        virtual public void Resize()
        {
            throw new NotImplementedException(Name + "нельзя изменить");
        }

        virtual public void Put(T value)
        {
            this.Put(value, Count);
        }

        virtual public void Put(T value, int index)
        {
            if (0 <= index && index <= Count)
            {
                ShiftRight(index);
                Values[index / size][index % size] = value;
                Count++;
            }
            else
                throw new ArgumentOutOfRangeException(nameof(index));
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
                ShiftLeft(index);
                return value;
            }
            else
                throw new ArgumentOutOfRangeException(nameof(index));
        }

        virtual public T this[int index]
        {
            get { return Values[index / size][index % size]; }
            set { Values[index / size][index % size] = value; }
        }

        public void ShiftRight(int index)
        {
            if (Count + 1 >= Length)
                Resize();
            for (var i = Count + 1; i > index; i--)
            {
                this[i] = this[i - 1];
            }
        }

        public void ShiftLeft(int index)
        {
            for (var i = index; i < Count - 1; i++)
            {
                this[i] = this[i + 1];
            }
            this[Count] = default(T);
        }
    }
}
