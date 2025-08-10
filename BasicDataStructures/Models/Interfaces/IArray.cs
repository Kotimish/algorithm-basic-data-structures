using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BasicDataStructures.Models.Interfaces
{
    /// <summary>
    /// Интерфейс для массивов
    /// </summary>
    internal interface IArray<T>
    {
        // количество выделений памяти
        public int realloc { get; set; } 
        public string Name { get; set; }

        public int Length { get; }

        public void Put(T value);

        public void Put(T value, int index);

        public T Get(T value, int index);

        public T Remove(int index);

        public T this[int index] { get; set; }
    }
}
