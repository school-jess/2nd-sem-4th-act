// See https://aka.ms/new-console-template for more information
namespace _2nd_sem_4th_act;

public class Book
{
    private string _title;
    private string _author;
    private int _yearPublished;
    private string _genre;

    public Book()
    {
        _title = "No Title";
        _author = "Unknown";
        _yearPublished = DateTime.Now.Year;
        _genre = "Unknown";
    }

    public Book(string title, string author)
    {
        _title = title;
        _author = author;
        _yearPublished = DateTime.Now.Year;
        _genre = "Unknown";
    }
    public Book(string title, string author, int yearPublished, string genre)
    {
        _title = title;
        _author = author;
        _yearPublished = yearPublished;
        _genre = genre;
    }

    public void DisplayInfo()
    {
        Console.WriteLine($"Title: {_title}");
        Console.WriteLine($"Author: {_author}");
        Console.WriteLine($"Year Published: {_yearPublished}");
        Console.WriteLine($"Genre: {_genre}");
    }
}

public class Program
{
    public static void Main()
    {
        Book defaultBookConstructor = new Book();
        defaultBookConstructor.DisplayInfo();
        Book firstBookConstructor = new Book("New Book", "Jess Mathew P. Evangelista");
        firstBookConstructor.DisplayInfo();
        Book secondBookConstructor = new Book("New Book 2", "Jess Mathew P. Evangelista", 2024, "Classic");
        secondBookConstructor.DisplayInfo();
    }
}