namespace onlineLibrary;
internal class Library : ILibraryRequest
{
    public List<Book> books = new List<Book>();


    public void AllBooks()
    {
        foreach (Book book in books)
        {

            Console.WriteLine($"Name: {book.Name} | author: {book.Author} | Year: {book.Year} . ");
        }
    }

    
    public void AddBook(Book book)
    {
        if (books.Any(b => b.Name == book.Name))
        {
            Console.WriteLine("book already exist in library");
            
        }

        books.Add(book);
        
    }

 
    

    public void Search(string value)
    {
        var sort = books.Where(x =>  x.Name == value );
        if (sort.Any()) {
            foreach (Book book in sort) {

                Console.WriteLine($"Name: {book.Name} | author: {book.Author} | Year: {book.Year} . ");
            }

        }
        else
        {
            Console.WriteLine();
            Console.WriteLine("book does not exist ");
        }
    }

    //public void sortBook(string value)
    //{
        
    //    if(value == "by Name")
    //    {
    //       var sorteByName = books.OrderBy(x => x.Name);
    //        foreach (Book book in sorteByName)
    //        {
    //            Console.WriteLine($" Name: {book.Name} , author: {book.Author} ,Year: {book.Year} . ");
    //        }


    //    }else if (value == "by Year"){
    //       var sorteByYear = books.OrderBy(x => x.Year);
    //        foreach (Book book in sorteByYear)
    //        {
    //            Console.WriteLine($" Name: {book.Name} , author: {book.Author} ,Year: {book.Year} . ");
    //        }

    //    }
    //    else
    //    {
    //        Console.WriteLine("write by Name or by Year");
    //    }
        





    //}

    
}
