public class Book : Publications
{
    private readonly int pages;

    public Book(string author, string title, int year, int pages)
        : base(author, title, year)
    {
        this.pages = pages;
    }

    public override string ToString()
    {
        return $"{base.ToString()}. Книга, {pages} стр.";
    }
}
