using System;
using System.Collections.Generic;

namespace Task5
{
    public class MaxHeap<T> where T : IComparable<T>
    {
        private readonly List<T> heap;

        public MaxHeap(T[] array)
        {
            heap = new List<T>(array ?? throw new ArgumentNullException(nameof(array)));
            BuildHeap();
        }

        public MaxHeap()
        {
            heap = new List<T>();
        }

        public int Count => heap.Count;
        public bool IsEmpty => heap.Count == 0;

        public T GetMax()
        {
            if (IsEmpty)
                throw new InvalidOperationException("Куча пуста");
            return heap[0];
        }

        public T RemoveMax()
        {
            if (IsEmpty)
                throw new InvalidOperationException("Куча пуста");

            T max = heap[0];
            heap[0] = heap[Count - 1];
            heap.RemoveAt(Count - 1);

            if (!IsEmpty)
                HeapifyDown(0);

            return max;
        }

        public void IncreaseKey(int index, T newValue)
        {
            if (index < 0 || index >= Count)
                throw new ArgumentOutOfRangeException(nameof(index));
            if (newValue.CompareTo(heap[index]) < 0)
                throw new ArgumentException("Новое значение меньше предыдущего");

            heap[index] = newValue;
            HeapifyUp(index);
        }

        public void Insert(T value)
        {
            heap.Add(value);
            HeapifyUp(Count - 1);
        }

        public MaxHeap<T> Merge(MaxHeap<T> other)
        {
            var arr = new List<T>(heap);
            arr.AddRange(other.heap);
            return new MaxHeap<T>(arr.ToArray());
        }

        private void BuildHeap()
        {
            for (int i = Count / 2 - 1; i >= 0; i--)
            {
                HeapifyDown(i);
            }
        }

        private void HeapifyUp(int index)
        {
            while (index > 0)
            {
                int parentIndex = (index - 1) / 2;
                if (heap[index].CompareTo(heap[parentIndex]) > 0)
                {
                    Swap(index, parentIndex);
                    index = parentIndex;
                }
                else
                {
                    break;
                }
            }
        }

        private void HeapifyDown(int index)
        {
            int count = Count;
            while (index * 2 + 1 < count)
            {
                int leftChild = 2 * index + 1;
                int rightChild = 2 * index + 2;
                int maxChild = leftChild;

                if (rightChild < count && heap[rightChild].CompareTo(heap[leftChild]) > 0)
                    maxChild = rightChild;

                if (heap[index].CompareTo(heap[maxChild]) >= 0)
                    break;

                Swap(index, maxChild);
                index = maxChild;
            }
        }

        private void Swap(int i, int j)
        {
            T temp = heap[i];
            heap[i] = heap[j];
            heap[j] = temp;
        }

        public void PrintHeap()
        {
            Console.WriteLine("Куча: " + string.Join(", ", heap));
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Тест max-кучи");
            var heap1 = new MaxHeap<int>(new[] { 2, 4, 5, 6, 1, 10, 51, 13, 8, 90, 19, 13 });
            heap1.PrintHeap();

            Console.WriteLine("Максимум: " + heap1.GetMax());

            Console.WriteLine("Удаленный максимум: " + heap1.RemoveMax());
            heap1.PrintHeap();

            heap1.Insert(95);
            Console.WriteLine("Добавление элемента 95");
            heap1.PrintHeap();

            heap1.IncreaseKey(3, 50);
            Console.WriteLine("Увеличение ключа для элемента под индексом 3 до 50");
            heap1.PrintHeap();

            Console.WriteLine("Слияние двух куч");
            heap1.PrintHeap();
            var heap2 = new MaxHeap<int>(new[] { 11, 16, 20, 31 });
            heap2.PrintHeap();
            var mergedHeap = heap1.Merge(heap2);
            Console.WriteLine("Слитые две кучи");
            mergedHeap.PrintHeap();
        }
    }
}