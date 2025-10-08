

using System;

namespace ConsoleApp12.Exceptions;

//internal class ProductCountIsZeroException : Exception
//{
//    public ProductCountIsZeroException()
//    {
//    }

//    public ProductCountIsZeroException(string message)
//        : base(message)
//    {
//    }

//    public ProductCountIsZeroException(string message, Exception innerException)
//        : base(message, innerException)
//    {
//    }
//}
//public abstract class Product
//{
//    public string Name { get; set; }
//    public double Price { get; set; }
//    public int Count { get; set; }
//    public Product(string name, double price, int count)
//    {
//        if (count <= 0)
//        {
//            throw new ProductCountIsZeroException("Product count cannot be zero or negative.");
//        }
//        Name = name;
//        Price = price;
//        Count = count;
//    }
//}
//public class Book : Product
//{
//    public string AuthorName { get; private set; }
//    public int PageCount { get; private set; }

//    public Book(string name, double price, int count, string authorName, int pageCount)
//        : base(name, price, count)
//    {
//        if (string.IsNullOrWhiteSpace(authorName))
//            throw new ArgumentNullException(nameof(authorName), "Author name cannot be null or empty.");
//        if (pageCount <= 0)
//            throw new ArgumentException("Page count must be greater than 0.");

//        AuthorName = authorName;
//        PageCount = pageCount;
//    }

    


    // 🔹 Custom Exception-lar
    public class CapacityLimitException : Exception
    {
        public CapacityLimitException(string message) : base(message) { }
    }

    public class ProductCountIsZeroException : Exception
    {
        public ProductCountIsZeroException(string message) : base(message) { }
    }

    public class NotFoundException : Exception
    {
        public NotFoundException(string message) : base(message) { }
    }

    // 🔹 Product (abstrakt class)
    public abstract class Product
    {
        private static int _idCounter = 1;
        public int Id { get; }
        public string Name { get; set; }
        public double Price { get; set; }
        public int Count { get; set; }
        public double TotalIncome { get; protected set; }

        protected Product(string name, double price, int count)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentNullException(nameof(name), "Name cannot be empty!");
            if (price <= 0)
                throw new ArgumentException("Price must be greater than 0!");
            if (count < 0)
                throw new ArgumentException("Count cannot be negative!");

            Id = _idCounter++;
            Name = name;
            Price = price;
            Count = count;
        }

        public abstract void Sell();
        public abstract void ShowInfo();
    }

    // 🔹 Book (Product-dan miras alır)
    public class Book : Product
    {
        public string AuthorName { get; private set; }
        public int PageCount { get; private set; }

        public Book(string name, double price, int count, string authorName, int pageCount)
            : base(name, price, count)
        {
            if (string.IsNullOrWhiteSpace(authorName))
                throw new ArgumentNullException(nameof(authorName), "Author name cannot be null or empty!");
            if (pageCount <= 0)
                throw new ArgumentException("Page count must be greater than 0!");

            AuthorName = authorName;
            PageCount = pageCount;
        }

        public override void ShowInfo()
        {
            Console.WriteLine("------ BOOK INFO ------");
            Console.WriteLine($"ID: {Id}");
            Console.WriteLine($"Name: {Name}");
            Console.WriteLine($"Author: {AuthorName}");
            Console.WriteLine($"Page Count: {PageCount}");
            Console.WriteLine($"Price: {Price} AZN");
            Console.WriteLine($"Count: {Count}");
            Console.WriteLine($"Total Income: {TotalIncome} AZN");
            Console.WriteLine("------------------------\n");
        }

        public override void Sell()
        {
            if (Count == 0)
                throw new ProductCountIsZeroException("Book count is zero. Cannot sell!");

            Count--;
            TotalIncome += Price;

            Console.WriteLine($"{Name} kitabından 1 ədəd satıldı. Qalan say: {Count}");
        }
    }

    // 🔹 Library class
    public class Library
    {
        public int BookLimit { get; private set; }
        public List<Book> Books { get; private set; }

        public Library(int bookLimit)
        {
            if (bookLimit <= 0)
                throw new ArgumentException("Book limit must be greater than 0!");

            BookLimit = bookLimit;
            Books = new List<Book>();
        }

        public void AddBook(Book book)
        {
            if (Books.Count >= BookLimit)
                throw new CapacityLimitException("Book limit exceeded!");

            Books.Add(book);
        }

        public Book? GetBookById(int? id)
        {
            if (id == null)
                throw new NullReferenceException("Id cannot be null!");

            return Books.FirstOrDefault(b => b.Id == id);
        }

        public void RemoveById(int? id)
        {
            if (id == null)
                throw new NullReferenceException("Id cannot be null!");

            var book = Books.FirstOrDefault(b => b.Id == id);
            if (book == null)
                throw new NotFoundException("Book not found!");

            Books.Remove(book);
        }
    }

    // 🔹 Program (Test üçün)
    internal class Program
    {
        static void Main()
        {
            try
            {
                Library library = new Library(2);

                Book book1 = new Book("1984", 15, 3, "George Orwell", 328);
                Book book2 = new Book("Animal Farm", 10, 2, "George Orwell", 144);

                library.AddBook(book1);
                library.AddBook(book2);

                Console.WriteLine("📚 Kitab siyahısı:");
                book1.ShowInfo();
                book2.ShowInfo();

                // Satış əməliyyatları
                book1.Sell();
                book1.Sell();
                book1.Sell();

                // Bu sətr exception yaradacaq çünki Count artıq 0-dır
                book1.Sell();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n❌ Xəta baş verdi: {ex.Message}");
            }
        }
    }






