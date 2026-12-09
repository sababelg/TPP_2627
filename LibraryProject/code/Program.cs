using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

public class Program
{
    static void Main()
    {
        Console.InputEncoding = Encoding.UTF8;
        Console.OutputEncoding = Encoding.UTF8;

        try
        {
            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("1. Добавить издание");
                Console.WriteLine("2. Удалить издание");
                Console.WriteLine("3. Показать каталог");
                Console.WriteLine("4. Выдать издание");
                Console.WriteLine("5. Вернуть издание");
                Console.WriteLine("0. Выйти");

                switch (ReadInt("Номер команды: ", 0))
                {
                    case 0:
                        return;
                    case 1:
                        AddFromInput();
                        break;
                    case 2:
                        RemoveFromInput();
                        break;
                    case 3:
                        ShowCatalog();
                        break;
                    case 4:
                        IssueFromInput();
                        break;
                    case 5:
                        ReturnFromInput();
                        break;
                    default:
                        Console.WriteLine("Такой команды нет.");
                        break;
                }
            }
        }
        catch (EndOfStreamException)
        {
        }
    }

    static void AddFromInput()
    {
        string type = ReadText("Тип (книга, журнал, аудиокнига): ").ToLowerInvariant();
        if (type != "книга" && type != "журнал" && type != "аудиокнига")
        {
            Console.WriteLine("Неизвестный тип издания.");
            return;
        }

        string author = ReadText("Автор или редактор: ");
        string title = ReadText("Название: ");
        int year = ReadInt("Год издания: ");

        Publications publication = type switch
        {
            "книга" => new Book(author, title, year, ReadInt("Число страниц: ")),
            "журнал" => new Magazine(author, title, year, ReadInt("Номер выпуска: ")),
            _ => new AudioBook(author, title, year, ReadInt("Длительность в минутах: "))
        };

        if (Publications.Add(publication))
            Console.WriteLine($"Добавлен экземпляр № {publication.Id}.");
        else
            Console.WriteLine("Экземпляр с таким номером уже есть в каталоге.");
    }

    static void RemoveFromInput()
    {
        int id = ReadInt("Номер экземпляра: ");
        if (Publications.Remove(id))
            Console.WriteLine("Экземпляр удалён.");
        else
            Console.WriteLine("Экземпляр не найден или уже выдан.");
    }

    static void ShowCatalog()
    {
        Console.WriteLine("Пустая строка отключает соответствующий фильтр.");
        Console.Write("Тип (книга, журнал, аудиокнига): ");
        string type = Console.ReadLine() ?? throw new EndOfStreamException();
        Console.Write("Статус (свободно, выдано): ");
        string status = Console.ReadLine() ?? throw new EndOfStreamException();
        Console.Write("Часть имени автора или названия: ");
        string query = Console.ReadLine() ?? throw new EndOfStreamException();

        List<Publications> publications = Publications.ViewCatalog(type, status, query);
        if (publications.Count == 0)
            Console.WriteLine("Издания не найдены.");

        foreach (Publications publication in publications)
            Console.WriteLine(publication.ToString());
    }

    static int ReadInt(string prompt, int minimum = 1)
    {
        while (true)
        {
            Console.Write(prompt);
            string input = Console.ReadLine() ?? throw new EndOfStreamException();
            if (int.TryParse(input, out int number) && number >= minimum)
                return number;

            Console.WriteLine($"Введите целое число, не меньшее {minimum}.");
        }
    }

    static string ReadText(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string input = Console.ReadLine() ?? throw new EndOfStreamException();
            string value = input.Trim();
            if (value.Length > 0)
                return value;

            Console.WriteLine("Введите непустую строку.");
        }
    }

    static void IssueFromInput()
    {
        int id = ReadInt("Номер экземпляра: ");
        Publications? publication = Publications.Find(id);
        if (publication == null || publication.IsIssued)
        {
            Console.WriteLine("Экземпляр не найден или уже выдан.");
            return;
        }

        int readerId = ReadInt("Номер читателя (0 для регистрации): ", 0);
        Reader? reader;
        if (readerId == 0)
        {
            string name = ReadText("Имя читателя: ");
            reader = Reader.Register(name);
            Console.WriteLine($"Читатель зарегистрирован под номером {reader.Id}.");
        }
        else
        {
            reader = Reader.Find(readerId);
        }

        if (reader == null)
        {
            Console.WriteLine("Читатель не найден.");
            return;
        }

        if (!reader.CanBorrow())
        {
            Console.WriteLine("У читателя уже три издания.");
            return;
        }

        if (!Publications.Issue(id))
        {
            Console.WriteLine("Выдать экземпляр не удалось.");
            return;
        }

        if (!reader.AddBook(publication))
        {
            Publications.Return(id);
            Console.WriteLine("Выдать экземпляр не удалось.");
            return;
        }

        Console.WriteLine($"Экземпляр № {id} выдан читателю {reader.Name} (№ {reader.Id}).");
    }

    static void ReturnFromInput()
    {
        int id = ReadInt("Номер экземпляра: ");
        Publications? publication = Publications.Find(id);
        if (publication == null || !publication.IsIssued)
        {
            Console.WriteLine("Экземпляр не найден или уже свободен.");
            return;
        }

        Reader? reader = Reader.FindBorrower(publication);
        if (reader == null)
        {
            Console.WriteLine("Не удалось найти читателя, которому выдан экземпляр.");
            return;
        }

        if (!Publications.Return(id))
        {
            Console.WriteLine("Вернуть экземпляр не удалось.");
            return;
        }

        reader.RemoveBook(publication);
        Console.WriteLine($"Экземпляр № {id} возвращён.");
    }
}
