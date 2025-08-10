using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace BasicDataStructures.Models
{
    /// <summary>
    /// Векторный Массив.
    /// При расширении увеличивает размер на заданный параметр 
    /// (по умолчанию на единицу).
    /// </summary>
    internal class VectorArray<T> : Array<T>
    {
        protected int ResizeParameter { get; set; }

        public VectorArray(int count = 1, int resizeParameter = 1) : base(count) 
        { 
            Name = "Динамический массив + " + resizeParameter;
            ResizeParameter = resizeParameter;
        }

        public override void Resize()
        {
            realloc++;
            T[] array = new T[(Count + 1) + ResizeParameter];
            Array.Copy(Values, array, Count);
            Values = array;
        }
    }
}
