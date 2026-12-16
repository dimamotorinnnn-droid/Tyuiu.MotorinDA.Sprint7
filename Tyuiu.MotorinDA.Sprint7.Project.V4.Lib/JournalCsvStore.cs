using System.Globalization;
using System.Text;

namespace Tyuiu.MotorinDA.Sprint7.Project.V4.Lib;

internal static class JournalCsvStore
{
    private static readonly string[] Header =
        ["Type", "CardNumber", "FullName", "Address", "Phone", "LoanId", "BookId", "IssuedOn", "ReturnedOn"];
    private const string DateFormat = "yyyy-MM-dd";
    private static readonly CultureInfo Culture = CultureInfo.InvariantCulture;

    internal static (List<Reader> Readers, List<Loan> Loans) Load(string path)
    {
        using var reader = new StreamReader(path, Encoding.UTF8);
        if (CsvFile.ReadRow(reader) is not { } header || !header.SequenceEqual(Header))
        {
            throw new InvalidDataException("Неверный заголовок CSV журнала.");
        }

        var readers = new List<Reader>();
        var loans = new List<Loan>();
        int recordNumber = 1;
        while (CsvFile.ReadRow(reader) is { } fields)
        {
            recordNumber++;
            if (fields.Count == Header.Length)
            {
                if (fields[0] == "Reader" && fields.Skip(5).All(string.IsNullOrEmpty))
                {
                    readers.Add(new Reader(fields[1], fields[2], fields[3], fields[4]));
                    continue;
                }

                if (fields[0] == "Loan" && fields.Skip(2).Take(3).All(string.IsNullOrEmpty) &&
                    int.TryParse(fields[5], NumberStyles.Integer, Culture, out int loanId) &&
                    int.TryParse(fields[6], NumberStyles.Integer, Culture, out int bookId) &&
                    DateOnly.TryParseExact(fields[7], DateFormat, Culture, DateTimeStyles.None, out DateOnly issued) &&
                    TryReadReturnDate(fields[8], out DateOnly? returned))
                {
                    loans.Add(new Loan(loanId, bookId, fields[1], issued, returned));
                    continue;
                }
            }

            throw new InvalidDataException($"Некорректная запись CSV журнала №{recordNumber}.");
        }

        return (readers, loans);
    }

    internal static void Save(string path, IEnumerable<Reader> readers, IEnumerable<Loan> loans)
    {
        IEnumerable<string> readerRecords = readers.Select(reader => string.Join(",", "Reader",
            CsvFile.Quote(reader.CardNumber), CsvFile.Quote(reader.FullName), CsvFile.Quote(reader.Address),
            CsvFile.Quote(reader.Phone), "", "", "", ""));
        IEnumerable<string> loanRecords = loans.Select(loan => string.Join(",", "Loan",
            CsvFile.Quote(loan.ReaderCardNumber), "", "", "", loan.Id.ToString(Culture),
            loan.BookId.ToString(Culture), loan.IssuedOn.ToString(DateFormat, Culture),
            loan.ReturnedOn?.ToString(DateFormat, Culture) ?? ""));
        CsvFile.Write(path, Header, readerRecords.Concat(loanRecords));
    }

    private static bool TryReadReturnDate(string value, out DateOnly? date)
    {
        bool parsed = DateOnly.TryParseExact(value, DateFormat, Culture, DateTimeStyles.None, out DateOnly result);
        date = parsed ? result : null;
        return parsed || value.Length == 0;
    }
}
