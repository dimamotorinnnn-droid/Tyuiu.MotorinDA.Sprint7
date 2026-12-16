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
        if (CsvFile.ReadRow(reader) is not { } header || !header.SequenceEqual(Header))
        {
            throw new InvalidDataException("Неверный заголовок CSV каталога книг.");
        }

        var books = new List<Book>();
        while (CsvFile.ReadRow(reader) is { } fields)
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

    public static void Save(string path, IEnumerable<Book> books)
    {
        CsvFile.Write(path, Header, books.Select(book => string.Join(",",
            book.Id.ToString(CultureInfo.InvariantCulture),
            CsvFile.Quote(book.Author),
            CsvFile.Quote(book.Title),
            book.PublicationYear.ToString(CultureInfo.InvariantCulture),
            book.Price.ToString(CultureInfo.InvariantCulture),
            book.IsNewEdition.ToString(),
            CsvFile.Quote(book.Annotation))));
    }
}
