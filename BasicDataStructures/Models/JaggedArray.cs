using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BasicDataStructures.Models
{
    internal class JaggedArray<T>: MatrixArray<T>
    {
        const int size = 10;

        public JaggedArray() : base()
        {
            Name = "Свободный массив";
        }

        public override void Resize()
        {
            realloc++;
            T[][] array = new T[Values.Length + 1][];
            Array.Copy(Values, array, Values.Length);
            Values = array;
            Values[Values.Length - 1] = new T[size];
        }
    }
}
