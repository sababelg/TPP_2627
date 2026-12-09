using System;
using System.Collections.Generic;

public class Reader
{
    private static List<Reader> readers = new List<Reader>();
    private List<Publications> books = new List<Publications>();

    public int Id { get; }
    public string Name { get; }

    public Reader(int id, string name)
    {
        Id = id;
        Name = name;
    }

    public static Reader Register(string name)
    {
        Reader reader = new Reader(readers.Count + 1, name);
        readers.Add(reader);
        return reader;
    }

    public static Reader? Find(int id)
    {
        foreach (Reader reader in readers)
        {
            if (reader.Id == id)
                return reader;
        }

        return null;
    }

    public static Reader? FindBorrower(Publications publication)
    {
        foreach (Reader reader in readers)
        {
            if (reader.HasBook(publication))
                return reader;
        }

        return null;
    }

    public bool CanBorrow()
    {
        return books.Count < 3;
    }

    public bool HasBook(Publications publication)
    {
        return books.Contains(publication);
    }

    public bool AddBook(Publications publication)
    {
        if (!CanBorrow() || HasBook(publication))
            return false;

        books.Add(publication);
        return true;
    }

    public bool RemoveBook(Publications publication)
    {
        return books.Remove(publication);
    }

    public override string ToString()
    {
        string borrowed = books.Count == 0
            ? "Нет взятых изданий"
            : string.Join(Environment.NewLine, books);

        return $"{Name}{Environment.NewLine}{borrowed}";
    }
}
