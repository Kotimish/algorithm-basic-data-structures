using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace BasicDataStructures.Models
{
    /// <summary>
    /// Внутренний структура в виде группы элементов с одинаковым приоритетом
    /// </summary>
    internal class PriorityGroup<T>
    {
        public int Priority { get; }
        public LinkedList<T> Elements { get; } = new LinkedList<T>();

        public PriorityGroup(int priority)
        {
            Priority = priority;
        }
    }

    /// <summary>
    /// Приоритетная очередь
    /// </summary>
    internal class PriorityQueue<T>
    {
        protected LinkedList<PriorityGroup<T>> Priorities { get; set; }
        public int Count { get; set; }

        //public PriorityQueue(int count = 100)
        //{
        //
        //}

        public void Enqueue(T item, int priority)
        {
            var current = Priorities.First;
            while (current != null)
            {
                if (current.Value.Priority == priority)
                {
                    current.Value.Elements.AddLast(item);
                    return;
                }
                // Если нашли больший приоритет, вставляем перед ним
                else if (current.Value.Priority < priority)
                {
                    
                    var newGroup = new PriorityGroup<T>(priority);
                    newGroup.Elements.AddLast(item);
                    Priorities.AddBefore(current, newGroup);
                    return;
                }
                // Переход к следующему элементу в связанном списке
                current = current.Next;
            }
            // Если не нашли, то добавляем в конец
            var group = new PriorityGroup<T>(priority);
            group.Elements.AddLast(item);
            Priorities.AddLast(group);
        }

        public T Dequeue()
        {
            if (Priorities.First == null)
                throw new InvalidOperationException("Очередь пуста");

            var firstGroup = Priorities.First.Value;
            var item = firstGroup.Elements.First.Value;

            // Удаляем элемент
            firstGroup.Elements.RemoveFirst();

            // Если группа опустела, то удаляем её
            if (firstGroup.Elements.Count == 0)
                Priorities.RemoveFirst();

            return item;
        }
    }
}
