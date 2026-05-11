using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;

namespace TwoThreeTreeBenchmark
{
    class Program
    {
        static void Main(string[] args)
        {
            const int SIZE = 10000;

            Random rnd = new Random();

            // =============================
            // Генерация массива
            // =============================
            int[] numbers = new int[SIZE];

            for (int i = 0; i < SIZE; i++)
                numbers[i] = rnd.Next(1, 100000);

            TwoThreeTree tree = new TwoThreeTree();

            List<OperationResult> insertResults = new List<OperationResult>();
            List<OperationResult> searchResults = new List<OperationResult>();
            List<OperationResult> deleteResults = new List<OperationResult>();

            // =====================================================
            // ВСТАВКА
            // =====================================================
            Console.WriteLine("========== ВСТАВКА ==========");

            for (int i = 0; i < numbers.Length; i++)
            {
                int operations = 0;

                Stopwatch sw = Stopwatch.StartNew();

                tree.Insert(numbers[i], ref operations);

                sw.Stop();

                insertResults.Add(new OperationResult
                {
                    Value = numbers[i],
                    Operations = operations,
                    TimeTicks = sw.ElapsedTicks
                });

                Console.WriteLine(
                    $"[{i + 1}] Вставка {numbers[i]} | " +
                    $"Операций: {operations} | " +
                    $"Время: {sw.ElapsedTicks} ticks"
                );
            }

            // =====================================================
            // ПОИСК 100 ЭЛЕМЕНТОВ
            // =====================================================
            Console.WriteLine("\n========== ПОИСК ==========");

            for (int i = 0; i < 100; i++)
            {
                int value = numbers[rnd.Next(numbers.Length)];

                int operations = 0;

                Stopwatch sw = Stopwatch.StartNew();

                bool found = tree.Search(value, ref operations);

                sw.Stop();

                searchResults.Add(new OperationResult
                {
                    Value = value,
                    Operations = operations,
                    TimeTicks = sw.ElapsedTicks
                });

                Console.WriteLine(
                    $"[{i + 1}] Поиск {value} | " +
                    $"Результат: {(found ? "Найден" : "Не найден")} | " +
                    $"Операций: {operations} | " +
                    $"Время: {sw.ElapsedTicks} ticks"
                );
            }

            // =====================================================
            // УДАЛЕНИЕ 1000 ЭЛЕМЕНТОВ
            // =====================================================
            Console.WriteLine("\n========== УДАЛЕНИЕ ==========");

            for (int i = 0; i < 1000; i++)
            {
                int value = numbers[rnd.Next(numbers.Length)];

                int operations = 0;

                Stopwatch sw = Stopwatch.StartNew();

                tree.Delete(value, ref operations);

                sw.Stop();

                deleteResults.Add(new OperationResult
                {
                    Value = value,
                    Operations = operations,
                    TimeTicks = sw.ElapsedTicks
                });

                Console.WriteLine(
                    $"[{i + 1}] Удаление {value} | " +
                    $"Операций: {operations} | " +
                    $"Время: {sw.ElapsedTicks} ticks"
                );
            }

            // =====================================================
            // СТАТИСТИКА
            // =====================================================
            Console.WriteLine("\n========== СРЕДНИЕ ЗНАЧЕНИЯ ==========");

            PrintStatistics("Вставка", insertResults);
            PrintStatistics("Поиск", searchResults);
            PrintStatistics("Удаление", deleteResults);

            Console.ReadKey();
        }

        static void PrintStatistics(string title, List<OperationResult> results)
        {
            double avgOperations = results.Average(r => r.Operations);
            double avgTime = results.Average(r => r.TimeTicks);

            long totalOperations = results.Sum(r => r.Operations);
            long totalTime = results.Sum(r => r.TimeTicks);

            Console.WriteLine($"{title}:");

            Console.WriteLine($"Общее количество операций: {totalOperations}");
            Console.WriteLine($"Общее время: {totalTime} ticks");

            Console.WriteLine($"Среднее количество операций: {avgOperations:F2}");
            Console.WriteLine($"Среднее время: {avgTime:F2} ticks");
        }
    }

    // =====================================================
    // Класс хранения результатов
    // =====================================================
    class OperationResult
    {
        public int Value { get; set; }
        public int Operations { get; set; }
        public long TimeTicks { get; set; }
    }

    // =====================================================
    // Узел дерева
    // =====================================================
    class Node
    {
        public List<int> Keys = new List<int>();
        public List<Node> Children = new List<Node>();

        public bool IsLeaf => Children.Count == 0;
    }

    // =====================================================
    // 2-3 дерево
    // =====================================================
    class TwoThreeTree
    {
        private Node root;

        // =====================================================
        // INSERT
        // =====================================================
        public void Insert(int value, ref int operations)
        {
            operations++;

            if (root == null)
            {
                root = new Node();
                root.Keys.Add(value);
                return;
            }

            Node newRoot = Insert(root, value, ref operations);

            if (newRoot != null)
                root = newRoot;
        }

        private Node Insert(Node node, int value, ref int operations)
        {
            operations++;

            if (node.IsLeaf)
            {
                node.Keys.Add(value);
                node.Keys.Sort();

                if (node.Keys.Count <= 2)
                    return null;

                return Split(node);
            }

            int index;

            if (value < node.Keys[0])
                index = 0;
            else if (node.Keys.Count == 1 || value < node.Keys[1])
                index = 1;
            else
                index = 2;

            Node splitNode = Insert(node.Children[index], value, ref operations);

            if (splitNode == null)
                return null;

            int promoted = splitNode.Keys[0];

            node.Keys.Add(promoted);
            node.Keys.Sort();

            node.Children.RemoveAt(index);

            node.Children.Insert(index, splitNode.Children[0]);
            node.Children.Insert(index + 1, splitNode.Children[1]);

            if (node.Keys.Count <= 2)
                return null;

            return Split(node);
        }

        private Node Split(Node node)
        {
            Node left = new Node();
            Node right = new Node();

            left.Keys.Add(node.Keys[0]);
            right.Keys.Add(node.Keys[2]);

            if (!node.IsLeaf)
            {
                left.Children.Add(node.Children[0]);
                left.Children.Add(node.Children[1]);

                right.Children.Add(node.Children[2]);
                right.Children.Add(node.Children[3]);
            }

            Node parent = new Node();
            parent.Keys.Add(node.Keys[1]);

            parent.Children.Add(left);
            parent.Children.Add(right);

            return parent;
        }

        // =====================================================
        // SEARCH
        // =====================================================
        public bool Search(int value, ref int operations)
        {
            return Search(root, value, ref operations);
        }

        private bool Search(Node node, int value, ref int operations)
        {
            operations++;

            if (node == null)
                return false;

            if (node.Keys.Contains(value))
                return true;

            if (node.IsLeaf)
                return false;

            if (value < node.Keys[0])
                return Search(node.Children[0], value, ref operations);

            if (node.Keys.Count == 1 || value < node.Keys[1])
                return Search(node.Children[1], value, ref operations);

            return Search(node.Children[2], value, ref operations);
        }

        // =====================================================
        // DELETE
        // =====================================================
        public void Delete(int value, ref int operations)
        {
            operations++;

            Delete(root, value, ref operations);
        }

        private void Delete(Node node, int value, ref int operations)
        {
            if (node == null)
                return;

            operations++;

            if (node.IsLeaf)
            {
                node.Keys.Remove(value);
                return;
            }

            int index;

            if (value < node.Keys[0])
                index = 0;
            else if (node.Keys.Count == 1 || value < node.Keys[1])
                index = 1;
            else
                index = 2;

            Delete(node.Children[index], value, ref operations);
        }
    }
}