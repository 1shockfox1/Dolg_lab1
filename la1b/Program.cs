using Faker;
using la1b;
using la1b.Models;
using Microsoft.EntityFrameworkCore;

using (BookContextContext db = new BookContextContext())
{
    // Метод для вывода результатов
    static void PrintQuery<T>(string header, IEnumerable<T> items, Action<T> print)
    {
        Console.WriteLine($"\n{header}");
        foreach (var item in items) print(item);
    }

    // Инициализация данных
    using (var book = new BookContextContext())
    {
        Console.WriteLine("Очистка таблиц...");
        db.Purchases.RemoveRange(db.Purchases);
        db.Books.RemoveRange(db.Books);
        db.Authors.RemoveRange(db.Authors);
        db.PublishingHouses.RemoveRange(db.PublishingHouses);
        db.Deliveries.RemoveRange(db.Deliveries);
        db.SaveChanges();

        Console.WriteLine("Добавление данных...");
        db.Authors.AddRange(
            new Author { CodeAuthor = 1, NameAuthor = "Васильев Петр Сидорович", Birthday = new DateTime(1975, 5, 15) },
            new Author { CodeAuthor = 2, NameAuthor = "Григорьев Иван Николаевич", Birthday = new DateTime(1980, 8, 20) },
            new Author { CodeAuthor = 3, NameAuthor = "Волков Александр Сергеевич", Birthday = new DateTime(1990, 3, 10) },
            new Author { CodeAuthor = 4, NameAuthor = "Иванов Сергей Петрович", Birthday = new DateTime(1978, 12, 5) },
            new Author { CodeAuthor = 56, NameAuthor = "Петров Дмитрий Алексеевич", Birthday = new DateTime(1985, 7, 25) }
        );

        db.PublishingHouses.AddRange(
            new PublishingHouse { CodePublish = 1, Publish = "Московский университет", City = "Москва" },
            new PublishingHouse { CodePublish = 2, Publish = "Питер Софт", City = "Санкт-Петербург" },
            new PublishingHouse { CodePublish = 3, Publish = "Наука и Техника", City = "Москва" },
            new PublishingHouse { CodePublish = 4, Publish = "Софт Пресс", City = "Екатеринбург" },
            new PublishingHouse { CodePublish = 5, Publish = "Книжный мир", City = "Казань" }
        );

        db.Deliveries.AddRange(
            new Delivery { CodeDelivery = 1, NameDelivery = "ООО Книготорг", NameCompany = "Книготорг", Phone = "1236785" },
            new Delivery { CodeDelivery = 2, NameDelivery = "ЗАО Буква", NameCompany = "Буква", Phone = "2348578" },
            new Delivery { CodeDelivery = 3, NameDelivery = "ИП Иванов", NameCompany = "Книжный мир", Phone = "123544" }
        );

        db.Books.AddRange(
            new Book { CodeBook = 1, TitleBook = "Мемуары", Pages = 280, Cost = 500, CodeAuthor = 56, CodePublish = 2 },
            new Book { CodeBook = 2, TitleBook = "Программирование на C#", Pages = 450, Cost = 150, CodeAuthor = 1, CodePublish = 2 },
            new Book { CodeBook = 3, TitleBook = "Базы данных SQL", Pages = 350, Cost = 150, CodeAuthor = 2, CodePublish = 1 },
            new Book { CodeBook = 4, TitleBook = "Софт для бизнеса", Pages = 380, Cost = 150, CodeAuthor = 3, CodePublish = 4 },
            new Book { CodeBook = 5, TitleBook = "Web-разработка", Pages = 500, Cost = 890, CodeAuthor = 4, CodePublish = 3 }
        );

        db.Purchases.AddRange(
            new Purchase { CodePurchase = 1, CodeBook = 2, CodeDelivery = 1, DateOrder = new DateTime(2002, 5, 15), Amount = 100 },
            new Purchase { CodePurchase = 2, CodeBook = 3, CodeDelivery = 2, DateOrder = new DateTime(2002, 8, 20), Amount = 50 },
            new Purchase { CodePurchase = 3, CodeBook = 1, CodeDelivery = 1, DateOrder = new DateTime(2003, 3, 10), Amount = 200 },
            new Purchase { CodePurchase = 4, CodeBook = 4, CodeDelivery = 3, DateOrder = new DateTime(2024, 3, 1), Amount = 30 },
            new Purchase { CodePurchase = 5, CodeBook = 5, CodeDelivery = 2, DateOrder = new DateTime(2024, 3, 5), Amount = 75 }
        );

        db.SaveChanges();
        Console.WriteLine($"БД заполнена. Авторов: {db.Authors.Count()}, Издательств: {db.PublishingHouses.Count()}, Книг: {db.Books.Count()}, Покупок: {db.Purchases.Count()}");
    }

    // Запросы
    using (var book = new BookContextContext())
    {
        // 1. Сортировка книг
        var books = db.Books
            .OrderBy(b => b.TitleBook)
            .ThenByDescending(b => b.Pages)
            .Select(b => new { b.CodeBook, b.TitleBook, b.Pages });
        PrintQuery("1) Сортировка книг", books, b => Console.WriteLine($"Код: {b.CodeBook}, Название: {b.TitleBook}, Страниц: {b.Pages}"));

        // 2. Книги с поставщиками
        var purchases = db.Purchases
            .Join(db.Books, p => p.CodeBook, b => b.CodeBook, (p, b) => new { p, b })
            .Join(db.Deliveries, x => x.p.CodeDelivery, d => d.CodeDelivery, (x, d) => new { x.b.TitleBook, x.b.Pages, d.NameDelivery })
            .Distinct();
        PrintQuery("2) Книги с поставщиками", purchases, x => Console.WriteLine($"Книга: {x.TitleBook}, Страниц: {x.Pages}, Поставщик: {x.NameDelivery}"));

        // 3. Издательства не из Москвы
        var publishersNotMoscow = db.PublishingHouses.Where(p => p.City != "Москва").Select(p => p.Publish);
        PrintQuery("3) Издательства не из Москвы", publishersNotMoscow, Console.WriteLine);

        // 4. Авторы на В-Г
        var authorsVG = db.Authors.Where(a => a.NameAuthor.StartsWith("В") || a.NameAuthor.StartsWith("Г")).Select(a => a.NameAuthor);
        PrintQuery("4) Авторы на В-Г", authorsVG, Console.WriteLine);

        // 5. Издательства с "софт"
        var softPublishers = db.PublishingHouses.Where(p => p.Publish.Contains("софт")).Select(p => p.Publish);
        PrintQuery("5) Издательства с 'софт'", softPublishers, Console.WriteLine);

        // 6. Поставки за 2002-2003
        //var deliveries2002_2003 = db.Purchases
            //.Where(p => p.DateOrder.Year is >= (object)2002 and <= (object)2003)
            //.Join(db.Deliveries, p => p.CodeDelivery, d => d.CodeDelivery, (p, d) => new { d.NameCompany, p.CodeBook })
            //.Join(db.Books, x => x.CodeBook, b => b.CodeBook, (x, b) => new { x.NameCompany, b.TitleBook })
            //.Distinct();
            //PrintQuery("6) Поставки за 2002-2003", deliveries2002_2003, x => Console.WriteLine($"{x.NameCompany} - {x.TitleBook}"));

        // 7. Стоимость страницы
        var costPerPage = db.Books
            .Where(b => b.Pages > 0 && b.Cost > 0)
            .Select(b => new { b.TitleBook, b.Pages, b.Cost, CostPerPage = b.Cost / b.Pages });
        PrintQuery("7) Стоимость страницы", costPerPage, b => Console.WriteLine($"{b.TitleBook}: {b.CostPerPage:F2} руб/стр"));

        // 8. Минимальная стоимость поставки
        var minTotal = db.Purchases
            .Join(db.Books, p => p.CodeBook, b => b.CodeBook, (p, b) => new { p, b.TitleBook, b.Cost, Total = b.Cost * p.Amount })
            .OrderBy(x => x.Total)
            .FirstOrDefault();
        Console.WriteLine(minTotal != null ? $"\n8) Мин. стоимость: {minTotal.Total} руб ({minTotal.TitleBook})" : "\n8) Нет данных");

        // 9. Сделки за последний месяц
        var lastMonth = DateTime.Now.AddMonths(-1);
        var recent = db.Purchases.Where(p => p.DateOrder >= lastMonth);
        Console.WriteLine(recent.Any() ? $"\n9) Сделок за месяц: {recent.Count()}" : "\n9) Нет сделок за последний месяц");

        // 10. Издательства книг по 150 руб
        var publishers150 = db.Books
            .Where(b => b.Cost == 150)
            .Join(db.PublishingHouses, b => b.CodePublish, p => p.CodePublish, (b, p) => p.Publish)
            .Distinct();
        PrintQuery("10) Издательства книг по 150 руб", publishers150, Console.WriteLine);

        // 11. Авторы младше среднего
        var avgYear = db.Authors.Average(a => a.Birthday.Value.Year);
        var younger = db.Authors
            .Where(a => a.Birthday.Value.Year > avgYear)
            .Select(a => new { a.NameAuthor, Age = DateTime.Now.Year - a.Birthday.Value.Year });
        PrintQuery("11) Авторы младше среднего", younger, a => Console.WriteLine($"{a.NameAuthor}, {a.Age} лет"));

        // 12. Update
        var memoBook = db.Books.FirstOrDefault(b => b.CodeAuthor == 56 && b.TitleBook == "Мемуары");
        if (memoBook != null) { memoBook.Pages = 300; db.SaveChanges(); Console.WriteLine("\n12) 'Мемуары' обновлены (300 стр)"); }

        // 13. Insert
        if (!db.PublishingHouses.Any(p => p.Publish == "Наука" && p.City == "Москва"))
        {
            db.PublishingHouses.Add(new PublishingHouse { CodePublish = db.PublishingHouses.Max(p => p.CodePublish) + 1, Publish = "Наука", City = "Москва" });
            db.SaveChanges();
            Console.WriteLine("\n13) Добавлено издательство 'Наука'");
        }
    }
}
