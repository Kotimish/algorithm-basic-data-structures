using BasicDataStructures.Models;
using BasicDataStructures.Models.Interfaces;
using System.Diagnostics;

namespace BasicDataStructures
{
    internal class Program
    {
        private static void putValues(IArray<int> array, int n)
        {
            for (int i = 0; i < n; i++)
                array.Put(i);
        }
        private static void putValuesAtPosition(IArray<int> array, int pos, int value = 0)
        {
            array.Put(value, pos);
        }
        private static void removeValues(IArray<int> array, int n)
        {
            for (int i = 0; i < n; i++)
                array.Remove(0);
        }

        private static void TestArrays()
        {
            Stopwatch sw = new Stopwatch();
            int countArrays = 5;
            IArray<int>[] arrays = new IArray<int>[countArrays];
            for (int N = 100; N <= 1000000; N *= 10)
            {
                Console.WriteLine("N = " + N.ToString());
                arrays[0] = new VectorArray<int>(resizeParameter: 1);
                arrays[1] = new VectorArray<int>(resizeParameter: 100);
                arrays[2] = new FactorArray<int>();
                arrays[3] = new JaggedArray<int>();
                arrays[4] = new ListWrapper<int>();
                for (int i = 0; i < countArrays; i++)
                {
                    if (arrays[i] == null)
                        break;
                    sw.Restart();
                    putValues(arrays[i], N);
                    sw.Stop();
                    Console.WriteLine(
                        "Операция добавление - " +
                        arrays[i].Name + ": " +
                        "Память - " + arrays[i].realloc.ToString() + "; " +
                        "Время - " + sw.ElapsedMilliseconds + " мс;"
                    );

                    sw.Restart();
                    removeValues(arrays[i], N);
                    sw.Stop();
                    Console.WriteLine(
                        "Операция удаления - " +
                        arrays[i].Name + ": " +
                        "Память - " + arrays[i].realloc.ToString() + "; " +
                        "Время - " + sw.ElapsedMilliseconds + " мс;"
                    );
                }

            }
        }

        static void Main(string[] args)
        {

            Console.WriteLine("Запуск программы");

            TestArrays();
            //TestMatrixArray();

            Console.WriteLine();
            Console.WriteLine("Завершение программы");
            Console.WriteLine("Нажмите любую клавишу...");
            Console.ReadKey();
        }
    }
}
