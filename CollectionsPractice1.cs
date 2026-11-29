namespace M1Practicee
{

    public class Book
    {
        public int BookId { get; set; }
        public string Title { get; set; }

        public string Author { get; set; }
        public int Price { get; set; }

        public void AddBook(int id, string title, string author, int price)
        {
            Book book = new Book();
            book.BookId = id;
            book.Title = title;
            book.Author = author;
            book.Price = price;

            CollectionsPractice1.BookList.Add(book);
        }

        public void RemoveBook(int id)
        {
            Book bookToRemove = null;
            foreach (Book book in CollectionsPractice1.BookList)
            {
                if (book.BookId == id)
                {
                    bookToRemove = book;
                    break;
                }
            }

            if (bookToRemove != null)
            {
                CollectionsPractice1.BookList.Remove(bookToRemove);
                Console.WriteLine("Book removed successfully");
            }
            else
            {
                Console.WriteLine("Book not found");
            }
        }

        public Book SearchBook(int id)
        {
            foreach (Book book in CollectionsPractice1.BookList)
            {
                if (book.BookId == id)
                {
                    return book;
                }
            }
            return null;
        }

        public void Display()
        {

            foreach (Book book in CollectionsPractice1.BookList)
            {
                Console.WriteLine("Book ID: " + book.BookId);
                Console.WriteLine("Title: " + book.Title);
                Console.WriteLine("Author: " + book.Author);
                Console.WriteLine("Price: " + book.Price);

            }
        }
        public void UpdatePrice(int id, int newPrice)
        {
            foreach (Book book in CollectionsPractice1.BookList)
            {
                if (book.BookId == id)
                {
                    book.Price = newPrice;
                    break;
                }
            }
        }

        public double CalculateTotalPrice()
        {
            double total = 0;

            foreach (Book book in CollectionsPractice1.BookList)
            {
                total = total + book.Price;
            }
            return total;
        }

    }

    public class CollectionsPractice1
    {
        public static List<Book> BookList { get; set; } = new List<Book>();

        public static void Main(string[] args)
        {


            while (true)
            {
                Book book = new Book();
                CollectionsPractice1 obj = new CollectionsPractice1();
                Console.WriteLine("1.Add a book");
                Console.WriteLine("2.Remove a book");
                Console.WriteLine("3.Search books by author");
                Console.WriteLine("4.Update price");
                Console.WriteLine("5.Calculate Total Price");
                Console.WriteLine("6.Exit");


                Console.WriteLine("Enter the input:");
                int input = Convert.ToInt32(Console.ReadLine());
                if (input == 1)
                {
                    Console.WriteLine("Enter Book ID: ");
                    int id = Convert.ToInt32(Console.ReadLine());
                    Console.WriteLine("Enter Title: ");
                    string title = Console.ReadLine();
                    Console.WriteLine("Enter Author:");
                    string author = Console.ReadLine();
                    Console.WriteLine("Enter Price: ");
                    int price = Convert.ToInt32(Console.ReadLine());

                    book.AddBook(id, title, author, price);
                    Console.WriteLine("Book added successfully");
                }
                else if (input == 2)
                {
                    Console.WriteLine("Enter the book id to remove");
                    int id = Convert.ToInt32(Console.ReadLine());
                    book.RemoveBook(id);

                }

                else if (input == 3)
                {
                    Console.WriteLine("Enter the book id");
                    int id = Convert.ToInt32(Console.ReadLine());
                    Book found = book.SearchBook(id);
                    if (found != null)
                    {
                        Console.WriteLine("Book found");
                        Console.WriteLine("Book ID: " + found.BookId);
                        Console.WriteLine("Book Title: " + found.Title);
                        Console.WriteLine("Book Author: " + found.Author);
                        Console.WriteLine("Book Price: " + found.Price);
                    }
                    else
                    {
                        Console.WriteLine("Book not found");
                    }

                }

                else if (input == 4)
                {
                    Console.WriteLine("Enter the  id");
                    int id = Convert.ToInt32(Console.ReadLine());
                    Console.WriteLine("Enter the new price");
                    int newPrice = Convert.ToInt32(Console.ReadLine());
                    book.UpdatePrice(id, newPrice);

                    Console.WriteLine("Updated book list");
                    book.Display();
                }

                else if (input == 5)
                {
                    double total = book.CalculateTotalPrice();
                    Console.WriteLine("Total price: " + total);
                }
                else if (input == 6)
                {
                    Console.WriteLine("Thank you for choossing us.System exiting");
                    break;
                }
            }
        }
    }
}