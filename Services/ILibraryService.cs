using Library.Models;

namespace Library.Services;

public interface ILibraryService
{
    void AddBook(Book volume);
    void UpdateBook(Book volume);
    void RemoveBook(string code);

    void AddReader(Reader member);
    void UpdateReader(Reader member);
    void RemoveReader(int ticketNum);

    Loan IssueBook(string code, int ticketNum, DateTime nowVal);
    decimal ReturnBook(int rentalId, DateTime nowVal);

    IReadOnlyList<Book> SearchBooks(string? textVal, int? yr, string? category, string orderBy);
}
