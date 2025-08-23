// See https://aka.ms/new-console-template for more information
using Module1FirstCode;

Console.WriteLine("Hello, World!");

Student banyu = new Student("Banyu", 20, "S12345");
banyu.DisplayInfo();
Book book1 = new Book("C# Programming", "John Doe", 2023);
book1.ISBN = 1234567890;
book1.DisplayInfo();

Book book2 = new Book(987654321);
book2.Title = "Advanced C#";
book2.Author = "Jane Smith";
book2.YearPublished = 2024;

book2.DisplayInfo();

Comic comic1 = new Comic();
comic1.Title = "Superhero Adventures";
comic1.Author = "Comic Creator";
comic1.YearPublished = 2022;
comic1.ISBN = 1122334455;
comic1.IsColor = true;

comic1.DisplayInfo();

comic1.NumberOfPages(0);


Console.WriteLine($"Is the comic '{comic1.Title}' in color? {comic1.IsColor}");

Book book3 = new Book();
book3.Title = "Mystery Novel";
book3.Author = "Mystery Writer";
book3.YearPublished = 2021;
book3.ISBN = 556677889;





book3.DisplayInfo();

banyu.Borrow(book1);
banyu.Borrow(book2);

banyu.Read(book2);
banyu.Read(book1);