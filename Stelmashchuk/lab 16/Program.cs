using Microsoft.EntityFrameworkCore;
using lab16;

using var db = new ApplicationContext();

if (!db.Authors.Any())
{
    var author1 = new Author { FirstName = "Тарас", LastName = "Шевченко" };
    var author2 = new Author { FirstName = "Іван", LastName = "Франко" };

    var book1 = new Book { Title = "Кобзар", Author = author1 };
    var book2 = new Book { Title = "Гайдамаки", Author = author1 };
    var book3 = new Book { Title = "Захар Беркут", Author = author2 };

    db.Add(author1);
    db.Add(author2);
    db.Add(book1);
    db.Add(book2);
    db.Add(book3);
    db.SaveChanges();
}

var books = db.Books.Include(b => b.Author).ToList();

foreach (var book in books)
{
    Console.WriteLine($"{book.Id}. {book.Title} — {book.Author.FirstName} {book.Author.LastName}");
}
