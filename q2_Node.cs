using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Listing_Books_Project_Q2
{
	class q2_Node
	{
        public q2_Book Data { get; set; }
        public q2_Node Left { get; set; }
        public q2_Node Right { get; set; }
        public int Height { get; set; }

        public q2_Node(q2_Book book)
        {
            Data = book;
            Height = 1;
        }
    }
}
