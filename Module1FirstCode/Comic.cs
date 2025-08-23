using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Linq;
using System.Threading.Tasks;

namespace Module1FirstCode
{
    public class Comic : Book
    {
        private bool isColor;
        public bool IsColor
        {
            get { return isColor; }
            set { isColor = value; }
        }

        public int NumberOfPages(int numberOfPages)
        {
            if (numberOfPages <= 0)
            {
                throw new ArgumentException("Number of pages must be a positive integer.");
            }
            return numberOfPages;
        }
      

    }
}