using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Listing_Books_Project_Q2
{
	class q2_Book
	{
        public string Title { get; set; }
        public string Author { get; set; }
        public int Year { get; set; }

        public q2_Book(string title, string author, int year)
        {
            Title = title;
            Author = author;
            Year = year;
        }

        public override string ToString()
        {
            return $"{Year} - {Title} by {Author}";
        }
    }
}
