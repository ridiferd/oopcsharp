using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Module1FirstCode
{
    public class Student
    {
        // Properties
        public string Name { get; set; }
        public int Age { get; set; }
        public string StudentId { get; set; }

        // Constructor
        public Student(string name, int age, string studentId)
        {
            Name = name;
            Age = age;
            StudentId = studentId;
        }

        // Method to display student information
        public void DisplayInfo()
        {
            Console.WriteLine($"Name: {Name}, Age: {Age}, Student ID: {StudentId}");
        }

        public void Read(Book book)
        {
            Console.WriteLine($"{Name} is reading '{book.Title}' by {book.Author}.");
        }

        public void Borrow(Book book)
        {
            Console.WriteLine($"{Name} has borrowed the book '{book.Title}'.");
        }

    }
}