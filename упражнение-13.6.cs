
using System;
using System.Reflection;

// Пользовательский атрибут
[AttributeUsage(AttributeTargets.Class, AllowMultiple = true)]
class DeveloperInfoAttribute : Attribute
{
    public string Developer { get; }
    public string Date { get; }

    public DeveloperInfoAttribute(string developer)
    {
        Developer = developer;
        Date = "Не указана";
    }

    public DeveloperInfoAttribute(string developer, string date)
    {
        Developer = developer;
        Date = date;
    }
}

// Класс книги
[DeveloperInfo("Ваше имя", "18.12.2026")]
class Book
{
    public string Name;
    public string Author;
    public string Publisher;

    public Book(string name, string author, string publisher)
    {
        Name = name;
        Author = author;
        Publisher = publisher;
    }

    public void Print()
    {
        Console.WriteLine(Name + " | " + Author + " | " + Publisher);
    }
}

// Делегат для сравнения книг
delegate int BookComparer(Book b1, Book b2);

// Контейнер для книг
class BookCollection
{
    private Book[] books;

    public BookCollection(Book[] books)
    {
        this.books = books;
    }

    // Сортировка книг
    public void Sort(BookComparer comparer)
    {
        for (int i = 0; i < books.Length - 1; i++)
        {
            for (int j = 0; j < books.Length - 1 - i; j++)
            {
                if (comparer(books[j], books[j + 1]) > 0)
                {
                    Book temp = books[j];
                    books[j] = books[j + 1];
                    books[j + 1] = temp;
                }
            }
        }
    }

    public void Print()
    {
        foreach (Book book in books)
        {
            book.Print();
        }
    }
}

class Program
{
    // Сравнение по названию
    static int CompareByName(Book b1, Book b2)
    {
        return string.Compare(b1.Name, b2.Name);
    }

    // Сравнение по автору
    static int CompareByAuthor(Book b1, Book b2)
    {
        return string.Compare(b1.Author, b2.Author);
    }

    // Сравнение по издательству
    static int CompareByPublisher(Book b1, Book b2)
    {
        return string.Compare(b1.Publisher, b2.Publisher);
    }

    static void Main()
    {
        Book[] books =
        {
            new Book("Война и мир", "Толстой", "Эксмо"),
            new Book("Преступление и наказание", "Достоевский", "АСТ"),
            new Book("Мастер и Маргарита", "Булгаков", "Эксмо"),
            new Book("Отцы и дети", "Тургенев", "Азбука")
        };

        BookCollection collection = new BookCollection(books);

        Console.WriteLine("Исходный список книг:");
        collection.Print();

        Console.WriteLine("\nСортировка по названию:");
        collection.Sort(CompareByName);
        collection.Print();

        Console.WriteLine("\nСортировка по автору:");
        collection.Sort(CompareByAuthor);
        collection.Print();

        Console.WriteLine("\nСортировка по издательству:");
        collection.Sort(CompareByPublisher);
        collection.Print();

        // Получение информации из атрибута
        Console.WriteLine("\nИнформация о разработчике:");

        object[] attributes = typeof(Book).GetCustomAttributes(
            typeof(DeveloperInfoAttribute), false);

        foreach (DeveloperInfoAttribute attribute in attributes)
        {
            Console.WriteLine("Разработчик: " + attribute.Developer);
            Console.WriteLine("Дата разработки: " + attribute.Date);
        }
    }
}