using System.Globalization;
using System.Text;

namespace Tyuiu.MotorinDA.Sprint7.Project.V4.Lib;

public static class BookCsvStore
{
    private static readonly string[] Header =
        ["Id", "Author", "Title", "PublicationYear", "Price", "IsNewEdition", "Annotation"];

    public static List<Book> Load(string path)
    {
        using var reader = new StreamReader(path, Encoding.UTF8);
        if (ReadRow(reader) is not { } header || !header.SequenceEqual(Header))
        {
            throw new InvalidDataException("Неверный заголовок CSV каталога книг.");
        }

        var books = new List<Book>();
        while (ReadRow(reader) is { } fields)
        {
            if (fields.Count != Header.Length ||
                !int.TryParse(fields[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out int id) ||
                !int.TryParse(fields[3], NumberStyles.Integer, CultureInfo.InvariantCulture, out int year) ||
                !decimal.TryParse(fields[4], NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint,
                    CultureInfo.InvariantCulture, out decimal price) ||
                !bool.TryParse(fields[5], out bool isNewEdition))
            {
                throw new InvalidDataException($"Неверная запись книги №{books.Count + 1}.");
            }

            books.Add(new Book(id, fields[1], fields[2], year, price, isNewEdition, fields[6]));
        }

        return books;
    }

    private static List<string>? ReadRow(TextReader reader)
    {
        if (reader.Peek() == -1)
        {
            return null;
        }

        var fields = new List<string>(Header.Length);
        while (true)
        {
            var field = new StringBuilder();
            if (reader.Peek() == '"')
            {
                reader.Read();
                while (true)
                {
                    int character = reader.Read();
                    if (character == -1)
                    {
                        throw new InvalidDataException("Поле CSV содержит незакрытую кавычку.");
                    }

                    if (character == '"')
                    {
                        if (reader.Peek() != '"')
                        {
                            break;
                        }

                        reader.Read();
                    }

                    field.Append((char)character);
                }
            }
            else
            {
                while (reader.Peek() is not (-1 or ',' or '\r' or '\n' or '"'))
                {
                    field.Append((char)reader.Read());
                }
            }

            fields.Add(field.ToString());
            int delimiter = reader.Read();
            switch (delimiter)
            {
                case ',':
                    continue;
                case '\r':
                    if (reader.Peek() == '\n')
                    {
                        reader.Read();
                    }

                    return fields;
                case '\n':
                case -1:
                    return fields;
                default:
                    throw new InvalidDataException("Неверный разделитель полей CSV.");
            }
        }
    }

    public static void Save(string path, IEnumerable<Book> books)
    {
        string destination = Path.GetFullPath(path);
        string temporaryPath = Path.Combine(Path.GetDirectoryName(destination)!, Path.GetRandomFileName());

        var stream = new FileStream(temporaryPath, FileMode.CreateNew, FileAccess.Write);
        try
        {
            using (stream)
            using (var writer = new StreamWriter(stream, Encoding.UTF8))
            {
                writer.WriteLine(string.Join(",", Header));
                foreach (Book book in books)
                {
                    writer.WriteLine(string.Join(",",
                        book.Id.ToString(CultureInfo.InvariantCulture),
                        Quote(book.Author),
                        Quote(book.Title),
                        book.PublicationYear.ToString(CultureInfo.InvariantCulture),
                        book.Price.ToString(CultureInfo.InvariantCulture),
                        book.IsNewEdition.ToString(),
                        Quote(book.Annotation)));
                }
            }

            File.Move(temporaryPath, destination, overwrite: true);
        }
        finally
        {
            File.Delete(temporaryPath);
        }
    }

    private static string Quote(string value) => "\"" + value.Replace("\"", "\"\"") + "\"";
}
