namespace bookStoreWithCount
{
    internal class Book
    {
        private static int _transactions = 0;
        private int _Id;
        private string _Title;
        private string _Author;
        public void setTrans()
        {
            _transactions++;
        }
        public int getTrans()
        {
            return _transactions;
        }
        public Book()
        {
            _Id = 0;
            _Title = string.Empty;
            _Author = string.Empty;
        }
        public Book(int id, string title, string author)
        {
            _Id = id;
            _Title = title;
            _Author = author;
        }
        public int getId()
        {
            return _Id;
        }
        public int setId(int id)
        {
            return _Id = id;
        }
        public string getTitle()
        {
            return _Title;
        }
        public string setTitle(string title)
        {
            return _Title = title;
        }
        public string getAuthor()
        {
            return _Author;
        }
        public string setAuthor(string author)
        {
            return _Author = author;
        }
        static void Main(string[] args)
        {
            Book book1 = new Book();
            book1.setTrans();
            book1.setId(1);
            book1.setTitle("1984");
            book1.setAuthor("George Orwell");

            Book book2 = new Book();
            book2.setTrans();
            Console.WriteLine("Please enter the Id number: ");
            book2.setId(int.Parse(Console.ReadLine()));
            Console.WriteLine("Please enter the book title: ");
            book2.setTitle(Console.ReadLine());
            Console.WriteLine("Please enter the Author's name: ");
            book2.setAuthor(Console.ReadLine());

            Book book3 = new Book(3, "Fahrenheit 451", "Kurt Vonnegut");
            book3.setTrans();

            Console.WriteLine("Please enter the id number: ");
            int tempId = int.Parse(Console.ReadLine());
            Console.WriteLine("Please enter the book title: ");
            string tempTitle = Console.ReadLine();
            Console.WriteLine("Please enter the author of the book: ");
            string tempAuthor = Console.ReadLine();
            Book book4 = new Book(tempId, tempTitle, tempAuthor);
            book4.setTrans();

            Console.WriteLine($"There are a total of {book1.getTrans()} books");
            displayBooks(book1);
            displayBooks(book2);
            displayBooks(book3);
            displayBooks(book4);
        }
        public static void displayBooks(Book book)
        {
            Console.WriteLine($"Book #{book._Id} is");
            Console.WriteLine($"{book._Title} by {book._Author}");
        }
    }
}
