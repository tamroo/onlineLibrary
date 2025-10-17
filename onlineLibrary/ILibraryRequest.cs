namespace onlineLibrary;
internal interface ILibraryRequest
{
    void AddBook(Book book);
    void AllBooks();
    void Search(string value);
    //void sortBook(string value);
}
