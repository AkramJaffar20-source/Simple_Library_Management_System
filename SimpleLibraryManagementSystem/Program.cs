using System;
using System.Collections.Generic;
using System.Linq;
public class Program
{
    public class Book
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public string Isbn { get; set; }
        public int PublishYear { get; set; }
        public bool IsAvailable { get; set; }
        public List<BookCopy> Copies { get; set; } = new();

        public Book(int id, string title, string author, string isbn, int publishYear)
        {
            Id = id;
            Title = title;
            Author = author;
            Isbn = isbn;
            PublishYear = publishYear;
            IsAvailable = true;
        }

        public override string ToString()
        {
            return $"{Title}-{Author}";
        }
    };
    public class BookCopy
    {
        public int CopyId { get; set; }
        public bool IsAvailable { get; set; } = true;
        public string ShelfNumber { get; set; }
        public string Condition { get; set; }
        public Book Book { get; set; }
    };

    public class Member
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public List<Loan> Loans = new();
    };

    public class Loan
    {
        public int Id { get; set; }
        public Member Member { get; set; }
        public BookCopy Copy { get; set; }
        public DateTime BorrowDate { get; set; }
        public DateTime? ReturnDate { get; set; }
    };

    public class Library
    {
        private List<Book> _books = new();
        private List<Member> _members = new();
        private List<Loan> _loans = new();
        public void AddBook(Book book)
        {
            bool exists = _books.Any(b => b.Isbn == book.Isbn);
            if (exists)
            {
                Console.WriteLine("Book already exists");
                return;
            }
            _books.Add(book);
            Console.WriteLine("book added successfully");
        }
        public void BorrowBook(int memberId, int copyId)
        {
            Member member = _members.FirstOrDefault(m => m.Id == memberId);
            if (member == null)
            {
                Console.WriteLine("member is not found");
                return;
            }
            BookCopy copy = _books.SelectMany(b => b.Copies).FirstOrDefault(c => c.CopyId == copyId);
            if (copy == null)
            {
                Console.WriteLine("copy is not found");
                return;
            }
            if (!copy.IsAvailable)
            {
                Console.WriteLine("copy is already borrowed");
                return;
            }
            Loan loan = new Loan
            {
                Id = _loans.Count + 1,
                Member = member,
                Copy = copy,
                BorrowDate = DateTime.Now
            };
            copy.IsAvailable = false;
            member.Loans.Add(loan);
            _loans.Add(loan);
            Console.WriteLine("book borrowed successfully");
        }
        public void RegisterMember(Member member)
        {
            bool exists = _members.Any(m => m.Id == member.Id);
            if (exists)
            {
                Console.WriteLine("-------member already exists-------");
                return;
            }
            _members.Add(member);
            Console.WriteLine("-------member registered successfully-------");
        }

        public void ReturnBook(int loanId)
        {
            Loan loan = _loans.FirstOrDefault(l => l.Id == loanId);
            if (loan == null)
            {
                Console.WriteLine("loan not found");
                return;
            }
            if (loan.ReturnDate != null)
            {
                Console.WriteLine("Book already returned");
                return;
            }
            loan.ReturnDate = DateTime.Now;
            loan.Copy.IsAvailable = true;
            Console.WriteLine("book returned successfully");
        }

        public Book? FindBookByIsbn(string isbn)
        {
            Book book = _books.FirstOrDefault(b => b.Isbn == isbn);
            return book;
        }
        public Book? FindBookById(int id)
        {
            return _books.FirstOrDefault(b => b.Id == id);
        }
        public List<Book> SearchBooks(string title)
        {
            return _books.Where(b => b.Title.Contains(title, StringComparison.OrdinalIgnoreCase)).ToList();
        }
    };


    public static void Main(string[] args)
    {
        Library library = new Library();
        while (true)
        {
            Console.WriteLine("\n=========Library Management System=========");
            Console.WriteLine("1-Add Book");
            Console.WriteLine("2-Register Member");
            Console.WriteLine("3-Borrow Book");
            Console.WriteLine("4-Return Book");
            Console.WriteLine("5-Find Book");
            Console.WriteLine("6-Exit");

            Console.WriteLine("\nEnter your choice: ");
            int choice = int.Parse(Console.ReadLine());
            switch (choice)
            {
                case 1:
                    Console.WriteLine("Enter book Id: ");
                    int bookId = int.Parse(Console.ReadLine());
                    Console.WriteLine("Enter book title: ");
                    string bookTitle = Console.ReadLine();
                    Console.WriteLine("Enter author name: ");
                    string author = Console.ReadLine();
                    Console.WriteLine("Enter Isbn: ");
                    string isbn = Console.ReadLine();
                    Console.WriteLine("Enter publish year: ");
                    int publishYear = int.Parse(Console.ReadLine());
                    Console.WriteLine("Enter number of copies: ");
                    int numberOfCopies = int.Parse(Console.ReadLine());
                    Book book = new Book(bookId, bookTitle, author, isbn, publishYear);
                    for (int i = 1; i <= numberOfCopies; ++i)
                    {
                        book.Copies.Add(new BookCopy
                        {
                            CopyId = i,
                            ShelfNumber = $"A{i}",
                            Condition = "new",
                            Book = book
                        });
                    }
                    library.AddBook(book);
                    break;

                case 2:
                    Member member = new Member();
                    Console.WriteLine("Enter member Id: ");
                    member.Id = int.Parse(Console.ReadLine());
                    Console.WriteLine("Enter member name: ");
                    member.Name = Console.ReadLine();
                    Console.WriteLine("Enter member email: ");
                    member.Email = Console.ReadLine();
                    library.RegisterMember(member);
                    break;

                case 3:
                    Console.WriteLine("Enter member id: ");
                    int memberId = int.Parse(Console.ReadLine());
                    Console.WriteLine("Enter copy id: ");
                    int copyId = int.Parse(Console.ReadLine());
                    library.BorrowBook(memberId, copyId);
                    break;

                case 4:
                    Console.WriteLine("Enter loan id: ");
                    int loanId = int.Parse(Console.ReadLine());
                    library.ReturnBook(loanId);
                    break;

                case 5:
                    Console.WriteLine("Enter isbn: ");
                    string Isbn = Console.ReadLine();
                    Book? _book = library.FindBookByIsbn(Isbn);
                    if (_book == null)
                    {
                        Console.WriteLine("book is not found");
                    }
                    else
                    {
                        Console.WriteLine($"\ntitle: {_book.Title}");
                        Console.WriteLine($"Author: {_book.Author}");
                        Console.WriteLine($"Year: {_book.PublishYear}");
                        Console.WriteLine("\nCopies: ");
                        int totalCopies = _book.Copies.Count;
                        int availableCopies = _book.Copies.Count(c => c.IsAvailable);
                        int borrowedCopies = totalCopies - availableCopies;
                        Console.WriteLine($"\nTotal Copies     : {totalCopies}");
                        Console.WriteLine($"Available Copies : {availableCopies}");
                        Console.WriteLine($"Borrowed Copies  : {borrowedCopies}");
                    }
                    break;

                case 6:
                    return;

                default:
                    Console.WriteLine("invalid choice");
                    break;

            }
        }
    }
}