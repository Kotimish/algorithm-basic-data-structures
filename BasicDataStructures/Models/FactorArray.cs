using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BasicDataStructures.Models
{
    internal class FactorArray<T> : Array<T>
    {
        protected int ResizeParameter { get; set; }

        public FactorArray(int count = 1, int resizeParameter = 2) : base(count) 
        { 
            Name = "Динамический массив * " + resizeParameter;
            ResizeParameter = resizeParameter;
        }

        public override void Resize()
        {
            realloc++;
            T[] array = new T[(Count + 1) * ResizeParameter];
            Array.Copy(Values, array, Count);
            Values = array;
        }
    }
}
