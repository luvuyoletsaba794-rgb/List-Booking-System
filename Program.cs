using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Listing_Books_Project_Q2
{
	class Program
	{
		static void Main(string[] args)
		{
            Console.WriteLine("Question 2: AVL Tree Book Search and Display\n");

            var sampleBooks = new List<q2_Book>
        {
            new q2_Book("The Silent Patient","Alex Michaelides",2019),
            new q2_Book("The Great Gatsby","F. Scott Fitzgerald",1925),
            new q2_Book("To Kill a Mockingbird","Harper Lee",1960),
            new q2_Book("1984","George Orwell",1949),
            new q2_Book("The Catcher in the Rye","J.D. Salinger",1951),
            new q2_Book("Pride and Prejudice","Jane Austen",1813),
            new q2_Book("Moby-Dick","Herman Melville",1851),
            new q2_Book("The Hobbit","J.R.R. Tolkien",1937),
            new q2_Book("Brave New World","Aldous Huxley",1932),
            new q2_Book("The Book Thief","Markus Zusak",2005),
            new q2_Book("The Road","Cormac McCarthy",2006),
            new q2_Book("Harry Potter and the Sorcerer's Stone","J.K. Rowling",1997),
            new q2_Book("The Girl with the Dragon Tattoo","Stieg Larsson",2005),
            new q2_Book("The Alchemist","Paulo Coelho",1988),
            new q2_Book("The Shining","Stephen King",1977),
            new q2_Book("Wuthering Heights","Emily Brontë",1847),
            new q2_Book("Catch-22","Joseph Heller",1961),
            new q2_Book("The Hunger Games","Suzanne Collins",2008),
            new q2_Book("The Da Vinci Code","Dan Brown",2003),
            new q2_Book("The Outsiders","S.E. Hinton",1967)
        };

            var tree = new q2_AVLTree();
            foreach (var book in sampleBooks)
            {
                tree.Insert(book);
            }

            Console.WriteLine("Books in Ascending Order of Year:\n");
            tree.DisplayAllBooks();

            tree.DisplayMostRecentBook();

            tree.DisplayBookCount();

            Console.Write("\nEnter a year to search for a book: ");
            if (int.TryParse(Console.ReadLine(), out int year))
            {
                tree.SearchBookByYear(year);
            }
            else
            {
                Console.WriteLine("Invalid input. Please enter a valid year.");
            }

            Console.WriteLine("\n=== End of Program ===");
            Console.ReadLine();
        }
	}
}
