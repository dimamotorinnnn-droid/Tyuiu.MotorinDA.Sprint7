using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.MotorinDA.Sprint7.Project.V4.Lib;

namespace Tyuiu.MotorinDA.Sprint7.Project.V4.Test;

[TestClass]
public sealed class BookCsvStoreTest
{
    private DirectoryInfo temporaryDirectory = null!;
    private string CsvPath => Path.Combine(temporaryDirectory.FullName, "books.csv");

    [TestInitialize]
    public void CreateDirectory()
    {
        temporaryDirectory = Directory.CreateTempSubdirectory("Sprint7-");
    }

    [TestCleanup]
    public void DeleteDirectory()
    {
        temporaryDirectory.Delete(recursive: true);
    }

    [TestMethod]
    public void SaveAndLoad_PreservesBooksAndEscapedText()
    {
        Book[] expected =
        [
            new Book(1, "Толстой", "Том 1, «Война и мир»", 2024, 250.50m, true, "Строка\r\n\r\n\"Цитата\""),
            new Book(2, "Пушкин", "Капитанская дочка", 2020, 100m, false, "")
        ];

        BookCsvStore.Save(CsvPath, expected);
        Book[] actual = BookCsvStore.Load(CsvPath).ToArray();

        CollectionAssert.AreEqual(expected, actual);
    }

    [TestMethod]
    public void SaveAndLoad_EmptyCatalogHasNoBooks()
    {
        BookCsvStore.Save(CsvPath, Array.Empty<Book>());

        Assert.AreEqual(0, BookCsvStore.Load(CsvPath).Count);
    }

    [TestMethod]
    public void Load_RejectsInvalidHeader()
    {
        File.WriteAllText(CsvPath, "Title,Author\nExample,Author");

        Assert.ThrowsException<InvalidDataException>(() => BookCsvStore.Load(CsvPath));
    }

    [TestMethod]
    public void Load_RejectsInvalidRow()
    {
        BookCsvStore.Save(CsvPath, Array.Empty<Book>());
        File.AppendAllText(CsvPath, "1,Author,Title,2024,bad-price,True,\"\"");

        Assert.ThrowsException<InvalidDataException>(() => BookCsvStore.Load(CsvPath));
    }
}
