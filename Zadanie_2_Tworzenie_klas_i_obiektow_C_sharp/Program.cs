using System;
using System.Collections.Generic;

namespace SimpleLibrary
{
    class Book
    {
        public string Title { get; set; }
        public string Author { get; set; }
        public bool IsAvailable { get; set; } = true;

        public Book() { }

        public Book(string title, string author)
        {
            Title = title;
            Author = author;
        }
    }

    class Member
    {
        public string Name { get; set; }
        public List<Loan> Loans { get; } = new List<Loan>();

        public Member() { }

        public Member(string name)
        {
            Name = name;
        }

        public void Borrow(Book book)
        {
            if (book == null)
            {
                Console.WriteLine("Book is null.");
                return;
            }

            if (book.IsAvailable)
            {
                var loan = new Loan(book, this);
                Loans.Add(loan);
                book.IsAvailable = false;
                Console.WriteLine($"{Name} borrowed: {book.Title}");
            }
            else
            {
                Console.WriteLine("Book is not available.");
            }
        }

        public void Return(Book book)
        {
            if (book == null)
            {
                Console.WriteLine("Book is null.");
                return;
            }

            Loan found = null;
            foreach (var loan in Loans)
            {
                if (loan.Book == book)
                {
                    found = loan;
                    break;
                }
            }

            if (found != null)
            {
                Loans.Remove(found);
                book.IsAvailable = true;
                Console.WriteLine($"{Name} returned: {book.Title}");
            }
            else
            {
                Console.WriteLine("This member does not have that book.");
            }
        }
    }

    class Loan
    {
        public Book Book { get; set; }
        public Member Member { get; set; }
        public DateTime BorrowDate { get; set; }

        public Loan()
        {
            BorrowDate = DateTime.Now;
        }

        public Loan(Book book, Member member)
        {
            Book = book;
            Member = member;
            BorrowDate = DateTime.Now;
        }
    }

    class Program
    {
        static void Main()
        {
            var b1 = new Book("The Hobbit", "J.R.R. Tolkien");
            var b2 = new Book("1984", "George Orwell");

            var m1 = new Member("Alice");
            var m2 = new Member("Bob");

            // test borrowing
            m1.Borrow(b1);    // Alice borrows The Hobbit
            m2.Borrow(b1);    // Bob tries to borrow but it's not available

            // Alice returns the book
            m1.Return(b1);

            // Now Bob can borrow it
            m2.Borrow(b1);

            Console.WriteLine();
            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
        }
    }
}
