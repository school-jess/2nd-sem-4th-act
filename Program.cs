// See https://aka.ms/new-console-template for more information
namespace _2nd_sem_4th_act;

public class Book
{
    private string _title;
    private string _author;
    private int _year;
    private string _genre;

    public Book(string title, string author, int year, string genre)
    {
        _title = title;
        _author = author;
        _year = year;
        _genre = genre;
    }
}

public class Program
{
    public static void Main()
    {
        Console.WriteLine("hello world");
    }
}