using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BasicDataStructures.Models
{
    /// <summary>
    /// Элемент связанного списка
    /// </summary>
    class Node<T>
    {
        public T Value;
        public Node<T> Next { get; set; }
        public Node<T> Previous { get; set; }

        public Node(T value)
        {
            this.Value = value;
        }
    }

    /// <summary>
    /// Связанный список
    /// </summary>
    internal class TestLinkedList<T>
    {
        // Первый элемент
        Node<T>? Head;
        // Последний элемент
        Node<T>? Tail;
        // Количество элементов в списке
        public int Count { get; private set; }

        public TestLinkedList()
        {
            Head = null;
            Tail = null;
            Count = 0;
        }

        public void Insert(T value)
        {
            Count++;
            Node<T> node = new Node<T>(value);
            if (Head == null)
                Head = node;
            else
                Tail.Next = node;
            Tail = node;
        }

        public void Insert(T value, int index)
        {
            Node<T> node = new Node<T>(value);
            Node<T> curr = Head;
            Node<T> prev = null;
            Count++;
            if ((index == 0) || (Head == null))
            {
                node.Next = Head;
                Head = node;
            }
            else
            {
                for (int i = 0; (i < index) && (i < Count); i++)
                {
                    if (curr == null) return;
                    prev = curr;
                    curr = curr.Next;
                }
                prev.Next = node;
                node.Next = curr;
            }
        }

        public void Remove(int index)
        {
            
        }
    }
}
