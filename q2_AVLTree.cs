using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Listing_Books_Project_Q2
{
	class q2_AVLTree
	{
        public q2_Node Root { get; private set; }

        public void Insert(q2_Book book)
        {
            Root = Insert(Root, book);
        }

        public void DisplayAllBooks()
        {
            if (Root == null)
            {
                Console.WriteLine("No books available.");
                return;
            }
            InOrderPrint(Root);
        }

        public void DisplayMostRecentBook()
        {
            if (Root == null)
            {
                Console.WriteLine("\nNo books available.");
                return;
            }

            var node = Root;
            while (node.Right != null)
                node = node.Right;

            Console.WriteLine($"\nMost Recent Book:\n{node.Data}");
        }

        public void DisplayBookCount()
        {
            int total = Count(Root);
            Console.WriteLine($"\nTotal Number of Books: {total}");
        }

        public void SearchBookByYear(int year)
        {
            var node = Search(Root, year);
            if (node != null)
                Console.WriteLine($"\nBook found: {node.Data}");
            else
                Console.WriteLine($"\nNo book found for the year {year}.");
        }

        private q2_Node Insert(q2_Node node, q2_Book book)
        {
            if (node == null) return new q2_Node(book);

            if (book.Year < node.Data.Year)
                node.Left = Insert(node.Left, book);
            else if (book.Year > node.Data.Year)
                node.Right = Insert(node.Right, book);
            else
                node.Right = Insert(node.Right, book);

            UpdateHeight(node);
            return Balance(node);
        }

        private q2_Node Search(q2_Node node, int year)
        {
            if (node == null) return null;
            if (year == node.Data.Year) return node;
            if (year < node.Data.Year) return Search(node.Left, year);
            return Search(node.Right, year);
        }

        private void InOrderPrint(q2_Node node)
        {
            if (node == null) return;
            InOrderPrint(node.Left);
            Console.WriteLine(node.Data.ToString());
            InOrderPrint(node.Right);
        }

        private int Count(q2_Node node)
        {
            if (node == null) return 0;
            return 1 + Count(node.Left) + Count(node.Right);
        }

        private int Height(q2_Node node) => node?.Height ?? 0;

        private void UpdateHeight(q2_Node node)
        {
            node.Height = 1 + Math.Max(Height(node.Left), Height(node.Right));
        }

        private int BalanceFactor(q2_Node node) => Height(node.Left) - Height(node.Right);

        private q2_Node Balance(q2_Node node)
        {
            int balance = BalanceFactor(node);

            if (balance > 1)
            {
                if (BalanceFactor(node.Left) < 0)
                    node.Left = RotateLeft(node.Left);
                return RotateRight(node);
            }

            if (balance < -1)
            {
                if (BalanceFactor(node.Right) > 0)
                    node.Right = RotateRight(node.Right);
                return RotateLeft(node);
            }

            return node;
        }

        private q2_Node RotateRight(q2_Node y)
        {
            var x = y.Left;
            var T2 = x.Right;

            x.Right = y;
            y.Left = T2;

            UpdateHeight(y);
            UpdateHeight(x);
            return x;
        }

        private q2_Node RotateLeft(q2_Node x)
        {
            var y = x.Right;
            var T2 = y.Left;

            y.Left = x;
            x.Right = T2;

            UpdateHeight(x);
            UpdateHeight(y);
            return y;
        }
    }
}
