using Library.Models;
using Library.Services;
using Library.Storage;

namespace Library;

public static class Program
{
    public static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.InputEncoding = System.Text.Encoding.UTF8;

        IRepository repoVal = new JsonStore("library.json");
        LibraryManager servVal = new LibraryManager(repoVal);
        servVal.MySeedIfEmpty();

        while (true)
        {
            Console.WriteLine("\n=== БІБЛІОТЕКА ===");
            Console.WriteLine("1. Книги\n2. Читачі\n3. Видача й повернення\n4. Пошук\n5. Статистика\n0. Вихід");
            Console.Write("> ");
            var choiceVal = Console.ReadLine();
            if (choiceVal == "0") break;

            if (choiceVal == "1")
            {
                // робота з книгами
                while (true)
                {
                    Console.WriteLine("\n--- Книги ---");
                    Console.WriteLine("1. Показати всі\n2. Додати\n3. Редагувати\n4. Видалити\n0. Назад");
                    Console.Write("> ");
                    var vybirVal = Console.ReadLine();
                    if (vybirVal == "0") break;

                    if (vybirVal == "1")
                    {
                        var spysokVal = servVal.FetchAllVolumes();
                        if (spysokVal.Count == 0) Console.WriteLine("Книг ще немає.");
                        else foreach (var kx in spysokVal)
                            Console.WriteLine($"{kx.Isbn} | {kx.Title} | {kx.Author} | {kx.Year} | {kx.Genre} | Всього: {kx.Copies} (Доступно: {servVal.FetchAvailableCopies(kx.Isbn)})");
                    }
                    else if (vybirVal == "2")
                    {
                        try
                        {
                            var kn = new Book();
                            Console.Write("ISBN: ");
                            kn.Isbn = (Console.ReadLine() ?? "").Trim();
                            if (string.IsNullOrEmpty(kn.Isbn)) { Console.WriteLine("ISBN не може бути порожнім!"); continue; }
                            Console.Write("Назва: ");
                            kn.Title = (Console.ReadLine() ?? "").Trim();
                            Console.Write("Автор: ");
                            kn.Author = (Console.ReadLine() ?? "").Trim();
                            Console.Write("Рік: ");
                            if (!int.TryParse(Console.ReadLine(), out int rikVal)) { Console.WriteLine("Некоректний рік!"); continue; }
                            kn.Year = rikVal;
                            Console.Write("Жанр: ");
                            kn.Genre = (Console.ReadLine() ?? "").Trim();
                            Console.Write("Кількість примірників: ");
                            if (!int.TryParse(Console.ReadLine(), out int kilkistVal) || kilkistVal < 0) { Console.WriteLine("Некоректна кількість!"); continue; }
                            kn.Copies = kilkistVal;

                            servVal.AddBook(kn);
                            Console.WriteLine("Книгу додано.");
                        }
                        catch (Exception exx) { Console.WriteLine("Помилка: " + exx.Message); }
                    }
                    else if (vybirVal == "3")
                    {
                        try
                        {
                            Console.Write("ISBN книги для редагування: ");
                            string code = (Console.ReadLine() ?? "").Trim();
                            var kn = new Book { Isbn = code };
                            Console.Write("Нова назва: ");
                            kn.Title = (Console.ReadLine() ?? "").Trim();
                            Console.Write("Новий автор: ");
                            kn.Author = (Console.ReadLine() ?? "").Trim();
                            Console.Write("Новий рік: ");
                            if (!int.TryParse(Console.ReadLine(), out int rikVal)) { Console.WriteLine("Некоректний рік!"); continue; }
                            kn.Year = rikVal;
                            Console.Write("Новий жанр: ");
                            kn.Genre = (Console.ReadLine() ?? "").Trim();
                            Console.Write("Нова кількість примірників: ");
                            if (!int.TryParse(Console.ReadLine(), out int kilkistVal) || kilkistVal < 0) { Console.WriteLine("Некоректна кількість!"); continue; }
                            kn.Copies = kilkistVal;

                            servVal.UpdateBook(kn);
                            Console.WriteLine("Книгу оновлено.");
                        }
                        catch (Exception exx) { Console.WriteLine("Помилка: " + exx.Message); }
                    }
                    else if (vybirVal == "4")
                    {
                        try
                        {
                            Console.Write("ISBN книги для видалення: ");
                            servVal.RemoveBook((Console.ReadLine() ?? "").Trim());
                            Console.WriteLine("Книгу видалено.");
                        }
                        catch (Exception exx) { Console.WriteLine("Помилка: " + exx.Message); }
                    }
                    else Console.WriteLine("Невідомий пункт меню!");
                }
            }
            else if (choiceVal == "2")
            {
                // робота з читачами
                while (true)
                {
                    Console.WriteLine("\n--- Читачі ---");
                    Console.WriteLine("1. Показати всіх\n2. Додати\n3. Редагувати\n4. Видалити\n0. Назад");
                    Console.Write("> ");
                    var vybirVal = Console.ReadLine();
                    if (vybirVal == "0") break;

                    if (vybirVal == "1")
                    {
                        var spysokVal = servVal.FetchAllMembers();
                        if (spysokVal.Count == 0) Console.WriteLine("Читачів ще немає.");
                        else foreach (var chx in spysokVal)
                            Console.WriteLine($"Квиток №{chx.CardNumber} | {chx.FullName} | Тел: {chx.Phone} | Реєстрація: {chx.RegisteredAt:yyyy-MM-dd}");
                    }
                    else if (vybirVal == "2")
                    {
                        try
                        {
                            Console.Write("Номер квитка (число): ");
                            if (!int.TryParse(Console.ReadLine(), out int nomerVal)) { Console.WriteLine("Некоректний номер квитка!"); continue; }
                            var chyt = new Reader { CardNumber = nomerVal, RegisteredAt = DateTime.Now };
                            Console.Write("ПІБ: ");
                            chyt.FullName = (Console.ReadLine() ?? "").Trim();
                            Console.Write("Телефон: ");
                            chyt.Phone = (Console.ReadLine() ?? "").Trim();
                            servVal.AddReader(chyt);
                            Console.WriteLine("Читача додано.");
                        }
                        catch (Exception exx) { Console.WriteLine("Помилка: " + exx.Message); }
                    }
                    else if (vybirVal == "3")
                    {
                        try
                        {
                            Console.Write("Номер квитка для редагування: ");
                            if (!int.TryParse(Console.ReadLine(), out int nomerVal)) { Console.WriteLine("Некоректний номер квитка!"); continue; }
                            var chyt = new Reader { CardNumber = nomerVal, RegisteredAt = DateTime.Now };
                            Console.Write("Нове ПІБ: ");
                            chyt.FullName = (Console.ReadLine() ?? "").Trim();
                            Console.Write("Новий телефон: ");
                            chyt.Phone = (Console.ReadLine() ?? "").Trim();
                            servVal.UpdateReader(chyt);
                            Console.WriteLine("Дані читача оновлено.");
                        }
                        catch (Exception exx) { Console.WriteLine("Помилка: " + exx.Message); }
                    }
                    else if (vybirVal == "4")
                    {
                        try
                        {
                            Console.Write("Номер квитка для видалення: ");
                            if (!int.TryParse(Console.ReadLine(), out int nomerVal)) { Console.WriteLine("Некоректний номер квитка!"); continue; }
                            servVal.RemoveReader(nomerVal);
                            Console.WriteLine("Читача видалено.");
                        }
                        catch (Exception exx) { Console.WriteLine("Помилка: " + exx.Message); }
                    }
                    else Console.WriteLine("Невідомий пункт меню!");
                }
            }
            else if (choiceVal == "3") MyRobotaZVydacheyu(servVal);
            else if (choiceVal == "4") MyPoshukKnyh(servVal);
            else if (choiceVal == "5") MyPokazatyStatystyku(servVal);
            else Console.WriteLine("Невірний вибір, спробуйте ще раз.");
        }
    }

    private static void MyRobotaZVydacheyu(LibraryManager servVal)
    {
        while (true)
        {
            Console.WriteLine("\n--- Видача й повернення ---");
            Console.WriteLine("1. Видати книгу\n2. Повернути книгу\n3. Активні видачі\n4. Всі видачі\n0. Назад");
            Console.Write("> ");
            var vybirVal = Console.ReadLine();
            if (vybirVal == "0") break;

            if (vybirVal == "1")
            {
                try
                {
                    Console.Write("ISBN книги: ");
                    string code = (Console.ReadLine() ?? "").Trim();
                    Console.Write("Номер квитка читача: ");
                    if (!int.TryParse(Console.ReadLine(), out int nomerVal)) { Console.WriteLine("Некоректний номер квитка!"); continue; }
                    var vyd = servVal.IssueBook(code, nomerVal, DateTime.Now);
                    Console.WriteLine($"Книгу видано! ID: {vyd.Id}, повернути до: {vyd.DueAt:yyyy-MM-dd}");
                }
                catch (Exception exx) { Console.WriteLine("Помилка: " + exx.Message); }
            }
            else if (vybirVal == "2")
            {
                try
                {
                    Console.Write("Введіть ID видачі: ");
                    if (!int.TryParse(Console.ReadLine(), out int idx2)) { Console.WriteLine("Некоректний ID!"); continue; }
                    decimal penya = servVal.ReturnBook(idx2, DateTime.Now);
                    if (penya > 0) Console.WriteLine($"Книгу повернуто. Прострочення! Штраф: {penya} грн.");
                    else Console.WriteLine("Книгу повернуто вчасно. Штрафу немає.");
                }
                catch (Exception exx) { Console.WriteLine("Помилка: " + exx.Message); }
            }
            else if (vybirVal == "3" || vybirVal == "4")
            {
                var spysokVal = servVal.FetchAllRentals();
                bool tilkyAktyvniVal = vybirVal == "3";
                int lichylnykVal = 0;
                foreach (var lx in spysokVal)
                {
                    if (tilkyAktyvniVal && lx.ReturnedAt != null) continue;
                    string statusVal = lx.ReturnedAt == null ? "На руках" : $"Повернуто {lx.ReturnedAt:yyyy-MM-dd} (Штраф: {lx.Penalty} грн)";
                    Console.WriteLine($"ID: {lx.Id} | ISBN: {lx.Isbn} | Квиток: {lx.CardNumber} | Видано: {lx.IssuedAt:yyyy-MM-dd} | До: {lx.DueAt:yyyy-MM-dd} | {statusVal}");
                    lichylnykVal++;
                }
                if (lichylnykVal == 0) Console.WriteLine("Записів немає.");
            }
            else Console.WriteLine("Невідомий пункт меню!");
        }
    }

    private static void MyPoshukKnyh(LibraryManager servVal)
    {
        Console.WriteLine("\n--- Пошук книг ---");
        Console.Write("Частина назви або автора (Enter щоб пропустити): ");
        string? tekstVal = Console.ReadLine();
        Console.Write("Рік видання (Enter щоб пропустити): ");
        string? rikStrVal = Console.ReadLine();
        int? rikVal = null;
        if (!string.IsNullOrWhiteSpace(rikStrVal))
        {
            if (int.TryParse(rikStrVal, out int rx)) rikVal = rx;
            else Console.WriteLine("Некоректний рік, фільтр по року проігноровано.");
        }
        Console.Write("Жанр (Enter щоб пропустити): ");
        string? zhanrVal = Console.ReadLine();
        Console.Write("Сортувати за (title / author / year): ");
        string order = Console.ReadLine() ?? "title";

        var rezultatyVal = servVal.SearchBooks(tekstVal, rikVal, zhanrVal, order);
        Console.WriteLine($"Знайдено книг: {rezultatyVal.Count}");
        foreach (var kx in rezultatyVal)
            Console.WriteLine($"{kx.Isbn} | {kx.Title} | {kx.Author} | {kx.Year} | {kx.Genre} | Примірників: {kx.Copies}");
    }

    private static void MyPokazatyStatystyku(LibraryManager servVal)
    {
        Console.WriteLine("\n=== СТАТИСТИКА ===");
        var knyzhky = servVal.FetchAllVolumes();
        var chytachiVal = servVal.FetchAllMembers();
        var vydachiVal = servVal.FetchAllRentals();

        // 1. 5 найпопулярніших книг
        Console.WriteLine("1) Топ-5 найпопулярніших книг:");
        var kilkistPoKnyziVal = new Dictionary<string, int>();
        foreach (var lx in vydachiVal)
        {
            if (kilkistPoKnyziVal.ContainsKey(lx.Isbn)) kilkistPoKnyziVal[lx.Isbn]++;
            else kilkistPoKnyziVal[lx.Isbn] = 1;
        }
        var topAll = new List<KeyValuePair<string, int>>(kilkistPoKnyziVal);
        topAll.Sort((ax, bx) => bx.Value.CompareTo(ax.Value));
        int maxTopVal = topAll.Count < 5 ? topAll.Count : 5;
        if (maxTopVal == 0) Console.WriteLine("  Ще не було видач.");
        for (int ix = 0; ix < maxTopVal; ix++)
        {
            string nazvaVal = topAll[ix].Key;
            foreach (var bx in knyzhky)
                if (bx.Isbn == topAll[ix].Key) { nazvaVal = bx.Title + " (" + bx.Author + ")"; break; }
            Console.WriteLine($"  {ix + 1}. {nazvaVal} — видач: {topAll[ix].Value}");
        }

        // 2. Читачі з простроченими книгами та сумою штрафу
        Console.WriteLine("\n2) Читачі з простроченими книгами:");
        bool yeBorzhnykyVal = false;
        DateTime zarazVal = DateTime.Now.Date;
        foreach (var chx in chytachiVal)
        {
            decimal sumaShtrafuVal = 0;
            int prosrochenoVal = 0;
            foreach (var lx in vydachiVal)
            {
                if (lx.CardNumber == chx.CardNumber && lx.ReturnedAt == null && zarazVal > lx.DueAt.Date)
                {
                    int dnivVal = (int)(zarazVal - lx.DueAt.Date).TotalDays;
                    sumaShtrafuVal += dnivVal * 5m;
                    prosrochenoVal++;
                }
            }
            if (prosrochenoVal > 0)
            {
                Console.WriteLine($"  Квиток №{chx.CardNumber} {chx.FullName} — прострочених книг: {prosrochenoVal}, штраф: {sumaShtrafuVal} грн");
                yeBorzhnykyVal = true;
            }
        }
        if (!yeBorzhnykyVal) Console.WriteLine("  Боржників немає.");

        // 3. Середня тривалість видачі в днях
        double sumaDnivVal = 0;
        int povernenoVal = 0;
        foreach (var lx in vydachiVal)
        {
            if (lx.ReturnedAt != null) { sumaDnivVal += (lx.ReturnedAt.Value - lx.IssuedAt).TotalDays; povernenoVal++; }
        }
        double serednyaVal = povernenoVal > 0 ? sumaDnivVal / povernenoVal : 0;
        Console.WriteLine($"\n3) Середня тривалість видачі: {serednyaVal:F1} дн.");

        // 4. Кількість видач за кожен місяць року
        Console.Write("\nВведіть рік для статистики по місяцях (Enter для поточного): ");
        string? rikStrVal = Console.ReadLine();
        int rikVal = DateTime.Now.Year;
        if (!string.IsNullOrWhiteSpace(rikStrVal) && !int.TryParse(rikStrVal, out rikVal))
        {
            Console.WriteLine("Некоректний рік, беру поточний.");
            rikVal = DateTime.Now.Year;
        }
        Console.WriteLine($"4) Видачі за місяцями ({rikVal} рік):");
        int[] misyatsiVal = new int[12];
        foreach (var lx in vydachiVal)
            if (lx.IssuedAt.Year == rikVal) misyatsiVal[lx.IssuedAt.Month - 1]++;
        for (int mx = 0; mx < 12; mx++)
            Console.WriteLine($"  Місяць {mx + 1,2}: {misyatsiVal[mx]}");
    }
}
