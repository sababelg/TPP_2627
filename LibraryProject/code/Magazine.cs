public class Magazine : Publications
{
    private readonly int issueNumber;

    public Magazine(string author, string title, int year, int issueNumber)
        : base(author, title, year)
    {
        this.issueNumber = issueNumber;
    }

    public override string ToString()
    {
        return $"{base.ToString()}. Журнал, выпуск № {issueNumber}.";
    }
}
