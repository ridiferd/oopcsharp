// directive
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

// namespace declaration
namespace Module1FirstCode
{
    public class Book
    {
       // Properties
        public string Title { get; set; }
        public string Author { get; set; }
        public int YearPublished { get; set; }

        // variable 
        
        private int isbn;
        public int ISBN
        {
            get { return isbn; }
            set
            {
                if (value > 0)
                {
                    isbn = value;
                }
                else
                {
                    throw new ArgumentException("ISBN must be a positive integer.");
                }
            }
        }
        


        // Constructor
        public Book(string title, string author, int yearPublished)
        {
            Title = title;
            Author = author;
            YearPublished = yearPublished;
        }

        public Book(int isbn)
        {
            ISBN = isbn;
        }

        public Book()
        {
            Title = "Unknown";
        }

        // Method to display book information
        public void DisplayInfo()
        {
            Console.WriteLine($"Title: {Title}, Author: {Author}, Year Published: {YearPublished}");
        } 

    }
}