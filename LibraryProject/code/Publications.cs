using System;
using System.Collections.Generic;

public class Publications
{
    private readonly string author;
    private readonly string title;
    private readonly int year;
    private bool isIssued;
    private static int nextId = 1;
    private static List<Publications> catalog = new List<Publications>();

    public int Id { get; }
    public string Author => author;
    public string Title => title;
    public int Year => year;
    public bool IsIssued => isIssued;

    public Publications(string author, string title, int year)
    {
        this.author = author;
        this.title = title;
        this.year = year;
        isIssued = false;
        Id = nextId;
        nextId++;
    }

    public override string ToString()
    {
        string status = IsIssued ? "выдано" : "свободно";
        return $"№ {Id}. «{Title}», {Author}, {Year} г. ({status})";
    }

    public static bool Add(Publications publication)
    {
        if (Find(publication.Id) != null)
            return false;

        catalog.Add(publication);
        return true;
    }

    public static Publications? Find(int id)
    {
        foreach (Publications publication in catalog)
        {
            if (publication.Id == id)
                return publication;
        }

        return null;
    }

    public static bool Remove(int id)
    {
        Publications? publication = Find(id);
        if (publication == null || publication.IsIssued)
            return false;

        return catalog.Remove(publication);
    }

    public static bool Issue(int id)
    {
        Publications? publication = Find(id);
        if (publication == null || publication.IsIssued)
            return false;

        publication.isIssued = true;
        return true;
    }

    public static bool Return(int id)
    {
        Publications? publication = Find(id);
        if (publication == null || !publication.IsIssued)
            return false;

        publication.isIssued = false;
        return true;
    }

    public static List<Publications> ViewCatalog(
        string type = "", string status = "", string query = "")
    {
        type = type.Trim().ToLowerInvariant();
        status = status.Trim().ToLowerInvariant();
        query = query.Trim();
        List<Publications> result = new List<Publications>();

        foreach (Publications publication in catalog)
        {
            bool matchesType = type switch
            {
                "" => true,
                "книга" => publication is Book,
                "журнал" => publication is Magazine,
                "аудиокнига" => publication is AudioBook,
                _ => false
            };

            bool matchesStatus = status switch
            {
                "" => true,
                "свободно" => !publication.IsIssued,
                "выдано" => publication.IsIssued,
                _ => false
            };

            bool matchesQuery = query.Length == 0
                || publication.Author.Contains(query, StringComparison.OrdinalIgnoreCase)
                || publication.Title.Contains(query, StringComparison.OrdinalIgnoreCase);

            if (matchesType && matchesStatus && matchesQuery)
                result.Add(publication);
        }

        return result;
    }
}
