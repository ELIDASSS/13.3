using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _13._3
{
    using System;

    public class LibraryItem
    {
        public string Title { get; set; }
        public string Author { get; set; }
        public int Year { get; set; }
        public bool IsAvailable { get; set; } = true;

        public LibraryItem(string title, string author, int year)
        {
            Title = title;
            Author = author;
            Year = year;
        }

        public virtual void DisplayInfo()
        {
            Console.WriteLine($"\"{Title}\" - {Author} ({Year})");
            Console.WriteLine($"Статус: {(IsAvailable ? "Доступно" : "Выдано")}");
        }

        public void BorrowItem()
        {
            if (IsAvailable)
            {
                IsAvailable = false;
                Console.WriteLine($"Материал \"{Title}\" выдан");
            }
            else
            {
                Console.WriteLine($"Материал \"{Title}\" уже выдан");
            }
        }

        public void ReturnItem()
        {
            IsAvailable = true;
            Console.WriteLine($"Материал \"{Title}\" возвращен");
        }
    }

    public class Book : LibraryItem
    {
        public int PageCount { get; set; }
        public string ISBN { get; set; }

        public Book(string title, string author, int year, int pageCount, string isbn)
            : base(title, author, year)
        {
            PageCount = pageCount;
            ISBN = isbn;
        }

        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"Страниц: {PageCount}, ISBN: {ISBN}");
        }
    }

    public class Magazine : LibraryItem
    {
        public int IssueNumber { get; set; }
        public string Frequency { get; set; }

        public Magazine(string title, string author, int year, int issueNumber, string frequency)
            : base(title, author, year)
        {
            IssueNumber = issueNumber;
            Frequency = frequency;
        }

        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"Выпуск: {IssueNumber}, Периодичность: {Frequency}");
        }
    }

    public class DVD : LibraryItem
    {
        public int Duration { get; set; }
        public string Rating { get; set; }

        public DVD(string title, string author, int year, int duration, string rating)
            : base(title, author, year)
        {
            Duration = duration;
            Rating = rating;
        }

        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"Продолжительность: {Duration} мин, Рейтинг: {Rating}");
        }
    }

    public class Audiobook : LibraryItem
    {
        public int Duration { get; set; }
        public string Narrator { get; set; }

        public Audiobook(string title, string author, int year, int duration, string narrator)
            : base(title, author, year)
        {
            Duration = duration;
            Narrator = narrator;
        }

        public override void DisplayInfo()
        {
            base.DisplayInfo();
            Console.WriteLine($"Длительность: {Duration} мин, Диктор: {Narrator}");
        }
    }

    class Program
    {
        static void Main()
        {
            var book = new Book("Преступление и наказание", "Ф. Достоевский", 1866, 551, "978-5-699-12345-6");
            var magazine = new Magazine("National Geographic", "Various", 2024, 3, "Ежемесячно");
            var dvd = new DVD("Интерстеллар", "К. Нолан", 2014, 169, "PG-13");
            var audiobook = new Audiobook("1984", "Дж. Оруэлл", 1949, 842, "И. Гордин");

            LibraryItem[] items = { book, magazine, dvd, audiobook };

            foreach (var item in items)
            {
                item.DisplayInfo();
                Console.WriteLine();
            }

            book.BorrowItem();
            book.BorrowItem();
            book.ReturnItem();
        }
    }
}
