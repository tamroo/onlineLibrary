using onlineLibrary;
using System.Net.Http.Headers;
using System.Xml;

class Program
{
    static void Main(string[] args)
    {
        Library library = new Library();
        
        library.AddBook(new Book("um", "George Orwell", 1949));
        library.AddBook(new Book("To Kill a Mockingbird", "Harper Lee", 1960));
        library.AddBook(new Book( "The Great Gatsby", "F. Scott Fitzgerald", 1925));
        library.AddBook(new Book( "Moby-Dick", "Herman Melville", 1851));


        while (true)
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("---------------- Lubrary ----------------");
            
            Console.WriteLine();

            Console.WriteLine("press 1 to Add new book ");
            Console.WriteLine("press 2 to acess Library ");
            Console.WriteLine("press 3 to search a book ");
            Console.WriteLine("press 0 to exit ");
            Console.WriteLine();
            Console.Write("Enter: ");
            Console.ResetColor();
            int choice = int.Parse(Console.ReadLine());
            while (choice != 1 && choice != 2 && choice != 3 && choice != 4 && choice != 0)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Enter correctly!!");

                choice = int.Parse(Console.ReadLine());
            }

            if (choice == 1) {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("_______________ adding book _______________ ");
                Console.WriteLine();
                Console.Write("Enter book title: ");
                Console.ResetColor();
                string Name = Console.ReadLine();
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.Write("Enter book author: ");
                Console.ResetColor();
                string Author = Console.ReadLine();
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.Write("Enter book relase date: ");
                Console.ResetColor();
                int Year = int.Parse(Console.ReadLine());

                while (Year > DateTime.Now.Year)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("we are not in the future ");
                    Year = int.Parse(Console.ReadLine());
                }

                library.AddBook(new Book(Name, Author, Year));
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("The book has been Successfully added");
                Console.WriteLine();
                Console.WriteLine($"Name: {Name} | author: {Author} | Year: {Year} . ");
                Console.ReadKey();
            }else if (choice==2)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("_______________ books _______________ ");
                Console.WriteLine();
                library.AllBooks();
                Console.ReadKey();
            }
            else if (choice==3) 
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("_______________ books _______________ ");
                Console.WriteLine();
                Console.Write("Enter book title: ");
                string Name = Console.ReadLine();
                library.Search(Name);
                Console.ReadKey();
               
            }
            else
            {
                Console.WriteLine("BYEE!! you exited a program");
                break;
            }



        }


        }


    }

