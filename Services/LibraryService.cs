using Library.Models;
using Library.Storage;

namespace Library.Services;

// головний сервіс бібліотеки
public class LibraryManager : ILibraryService
{
    private IRepository _repoVal;
    private LibraryData _daniVal;

    public LibraryManager(IRepository repoVal)
    {
        _repoVal = repoVal;
        _daniVal = _repoVal.Load();
    }

    public List<Book> FetchAllVolumes() => _daniVal.Books;
    public List<Reader> FetchAllMembers() => _daniVal.Readers;
    public List<Loan> FetchAllRentals() => _daniVal.Loans;

    // скільки примірників ще є в бібліотеці
    public int FetchAvailableCopies(string code)
    {
        Book? kn = null;
        foreach (var bx in _daniVal.Books)
            if (bx.Isbn == code) { kn = bx; break; }
        if (kn == null) return 0;

        int vydanoVal = 0;
        foreach (var lx in _daniVal.Loans)
            if (lx.Isbn == code && lx.ReturnedAt == null) vydanoVal++;
        return kn.Copies - vydanoVal;
    }

    public void AddBook(Book volume)
    {
        foreach (var bx in _daniVal.Books)
            if (bx.Isbn == volume.Isbn) throw new Exception("Книга з таким ISBN вже є!");
        _daniVal.Books.Add(volume);
        _repoVal.Save(_daniVal);
    }

    public void UpdateBook(Book volume)
    {
        Book? znaydenaVal = null;
        for (int ix = 0; ix < _daniVal.Books.Count; ix++)
            if (_daniVal.Books[ix].Isbn == volume.Isbn) { znaydenaVal = _daniVal.Books[ix]; break; }
        if (znaydenaVal == null) throw new Exception("Книгу не знайдено!");

        znaydenaVal.Title = volume.Title;
        znaydenaVal.Author = volume.Author;
        znaydenaVal.Year = volume.Year;
        znaydenaVal.Genre = volume.Genre;
        znaydenaVal.Copies = volume.Copies;
        _repoVal.Save(_daniVal);
    }

    public void RemoveBook(string code)
    {
        // перевірка чи книга зараз не видана
        foreach (var lx in _daniVal.Loans)
            if (lx.Isbn == code && lx.ReturnedAt == null)
                throw new Exception("Не можна видалити книгу, бо вона ще у читача!");

        int idxVal = -1;
        for (int ix = 0; ix < _daniVal.Books.Count; ix++)
            if (_daniVal.Books[ix].Isbn == code) { idxVal = ix; break; }
        if (idxVal == -1) throw new Exception("Книгу з таким ISBN не знайдено!");

        _daniVal.Books.RemoveAt(idxVal);
        _repoVal.Save(_daniVal);
    }

    public void AddReader(Reader member)
    {
        foreach (var rx in _daniVal.Readers)
            if (rx.CardNumber == member.CardNumber) throw new Exception("Читач з таким номером квитка вже існує!");
        _daniVal.Readers.Add(member);
        _repoVal.Save(_daniVal);
    }

    public void UpdateReader(Reader member)
    {
        Reader? chyt = null;
        for (int ix = 0; ix < _daniVal.Readers.Count; ix++)
            if (_daniVal.Readers[ix].CardNumber == member.CardNumber) { chyt = _daniVal.Readers[ix]; break; }
        if (chyt == null) throw new Exception("Читача не знайдено!");

        chyt.FullName = member.FullName;
        chyt.Phone = member.Phone;
        chyt.RegisteredAt = member.RegisteredAt;
        _repoVal.Save(_daniVal);
    }

    public void RemoveReader(int ticketNum)
    {
        // не можна видалити читача з невернутими книгами
        foreach (var lx in _daniVal.Loans)
            if (lx.CardNumber == ticketNum && lx.ReturnedAt == null)
                throw new Exception("У читача є невернуті книги, видалення неможливе!");

        int idxVal = -1;
        for (int ix = 0; ix < _daniVal.Readers.Count; ix++)
            if (_daniVal.Readers[ix].CardNumber == ticketNum) { idxVal = ix; break; }
        if (idxVal == -1) throw new Exception("Читача не знайдено!");

        _daniVal.Readers.RemoveAt(idxVal);
        _repoVal.Save(_daniVal);
    }

    public Loan IssueBook(string code, int ticketNum, DateTime nowVal)
    {
        Book? kn = null;
        foreach (var bx in _daniVal.Books)
            if (bx.Isbn == code) { kn = bx; break; }
        if (kn == null) throw new Exception("Книгу не знайдено!");

        Reader? chyt = null;
        foreach (var rx in _daniVal.Readers)
            if (rx.CardNumber == ticketNum) { chyt = rx; break; }
        if (chyt == null) throw new Exception("Читача не знайдено!");

        int naRukahVal = 0;
        foreach (var lx in _daniVal.Loans)
            if (lx.CardNumber == ticketNum && lx.ReturnedAt == null) naRukahVal++;
        if (naRukahVal >= 3) throw new Exception("Читач вже має 3 книги! Більше брати не можна.");

        int vydanoKnyhVal = 0;
        foreach (var lx in _daniVal.Loans)
            if (lx.Isbn == code && lx.ReturnedAt == null) vydanoKnyhVal++;
        if (vydanoKnyhVal >= kn.Copies) throw new Exception("Усі примірники цієї книги вже видані!");

        int maxIdVal = 0;
        foreach (var lx in _daniVal.Loans)
            if (lx.Id > maxIdVal) maxIdVal = lx.Id;

        var vyd = new Loan
        {
            Id = maxIdVal + 1,
            Isbn = code,
            CardNumber = ticketNum,
            IssuedAt = nowVal,
            DueAt = nowVal.AddDays(14),
            ReturnedAt = null,
            Penalty = 0
        };
        _daniVal.Loans.Add(vyd);
        _repoVal.Save(_daniVal);
        return vyd;
    }

    public decimal ReturnBook(int rentalId, DateTime nowVal)
    {
        Loan? vyd = null;
        foreach (var lx in _daniVal.Loans)
            if (lx.Id == rentalId) { vyd = lx; break; }
        if (vyd == null) throw new Exception("Запис про видачу не знайдено!");
        if (vyd.ReturnedAt != null) throw new Exception("Ця книга вже була повернута!");

        vyd.ReturnedAt = nowVal;
        decimal penya = 0;
        if (nowVal.Date > vyd.DueAt.Date)
        {
            int dnivVal = (int)(nowVal.Date - vyd.DueAt.Date).TotalDays;
            penya = dnivVal * 5m;
        }
        vyd.Penalty = penya;
        _repoVal.Save(_daniVal);
        return penya;
    }

    public IReadOnlyList<Book> SearchBooks(string? textVal, int? yr, string? category, string orderBy)
    {
        var spysokVal = new List<Book>();
        foreach (var bx in _daniVal.Books)
        {
            bool pidhodytVal = true;
            if (!string.IsNullOrWhiteSpace(textVal))
            {
                string tx = textVal.ToLower();
                if (!bx.Title.ToLower().Contains(tx) && !bx.Author.ToLower().Contains(tx)) pidhodytVal = false;
            }
            if (yr != null && bx.Year != yr.Value) pidhodytVal = false;
            if (!string.IsNullOrWhiteSpace(category) && !bx.Genre.ToLower().Contains(category.ToLower())) pidhodytVal = false;
            if (pidhodytVal) spysokVal.Add(bx);
        }

        // сортування бульбашкою
        string sx = (orderBy ?? "").ToLower();
        for (int ix = 0; ix < spysokVal.Count - 1; ix++)
        {
            for (int jx = 0; jx < spysokVal.Count - ix - 1; jx++)
            {
                bool minyatyVal = false;
                if (sx == "author" || sx == "автор")
                    minyatyVal = string.Compare(spysokVal[jx].Author, spysokVal[jx + 1].Author, StringComparison.OrdinalIgnoreCase) > 0;
                else if (sx == "year" || sx == "рік")
                    minyatyVal = spysokVal[jx].Year > spysokVal[jx + 1].Year;
                else
                    minyatyVal = string.Compare(spysokVal[jx].Title, spysokVal[jx + 1].Title, StringComparison.OrdinalIgnoreCase) > 0;

                if (minyatyVal)
                {
                    var tempVal = spysokVal[jx];
                    spysokVal[jx] = spysokVal[jx + 1];
                    spysokVal[jx + 1] = tempVal;
                }
            }
        }
        return spysokVal;
    }

    // тестові дані якщо база порожня
    public void MySeedIfEmpty()
    {
        if (_daniVal.Books.Count > 0 || _daniVal.Readers.Count > 0) return;

        _daniVal.Books.Add(new Book { Isbn = "978-0-00-000001-1", Title = "Тіні старого парку", Author = "Загребельний Олексій", Year = 2018, Genre = "Роман", Copies = 3 });
        _daniVal.Books.Add(new Book { Isbn = "978-0-00-000002-2", Title = "Алгоритми для початківців", Author = "Мельник Тарас", Year = 2021, Genre = "Навчальна", Copies = 2 });
        _daniVal.Books.Add(new Book { Isbn = "978-0-00-000003-3", Title = "Загадка північного маяка", Author = "Кравчук Софія", Year = 2015, Genre = "Детектив", Copies = 4 });
        _daniVal.Books.Add(new Book { Isbn = "978-0-00-000004-4", Title = "Основи баз даних", Author = "Лисенко Андрій", Year = 2020, Genre = "Навчальна", Copies = 2 });
        _daniVal.Books.Add(new Book { Isbn = "978-0-00-000005-5", Title = "Подорож крізь туман", Author = "Савченко Ірина", Year = 2019, Genre = "Фантастика", Copies = 3 });
        _daniVal.Books.Add(new Book { Isbn = "978-0-00-000006-6", Title = "Історія карпатських гір", Author = "Бойко Василь", Year = 2012, Genre = "Історія", Copies = 1 });

        _daniVal.Readers.Add(new Reader { CardNumber = 101, FullName = "Іваненко Петро Олександрович", Phone = "+380001112233", RegisteredAt = DateTime.Now.AddMonths(-6) });
        _daniVal.Readers.Add(new Reader { CardNumber = 102, FullName = "Коваленко Олена Вікторівна", Phone = "+380002223344", RegisteredAt = DateTime.Now.AddMonths(-4) });
        _daniVal.Readers.Add(new Reader { CardNumber = 103, FullName = "Ткаченко Максим Ігорович", Phone = "+380003334455", RegisteredAt = DateTime.Now.AddMonths(-2) });

        var d1x = DateTime.Now.AddDays(-25);
        _daniVal.Loans.Add(new Loan { Id = 1, Isbn = "978-0-00-000001-1", CardNumber = 101, IssuedAt = d1x, DueAt = d1x.AddDays(14), ReturnedAt = d1x.AddDays(10), Penalty = 0 });
        var d2x = DateTime.Now.AddDays(-20);
        _daniVal.Loans.Add(new Loan { Id = 2, Isbn = "978-0-00-000003-3", CardNumber = 102, IssuedAt = d2x, DueAt = d2x.AddDays(14), ReturnedAt = null, Penalty = 0 });
        var d3x = DateTime.Now.AddDays(-5);
        _daniVal.Loans.Add(new Loan { Id = 3, Isbn = "978-0-00-000002-2", CardNumber = 101, IssuedAt = d3x, DueAt = d3x.AddDays(14), ReturnedAt = null, Penalty = 0 });
        _repoVal.Save(_daniVal);
    }
}
