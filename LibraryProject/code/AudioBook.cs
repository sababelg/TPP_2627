public class AudioBook : Publications
{
    private readonly int durationMinutes;

    public AudioBook(string author, string title, int year, int durationMinutes)
        : base(author, title, year)
    {
        this.durationMinutes = durationMinutes;
    }

    public override string ToString()
    {
        return $"{base.ToString()}. Аудиокнига, {durationMinutes} мин.";
    }
}
