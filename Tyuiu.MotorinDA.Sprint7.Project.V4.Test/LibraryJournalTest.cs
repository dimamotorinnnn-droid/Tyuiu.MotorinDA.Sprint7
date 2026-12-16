using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.MotorinDA.Sprint7.Project.V4.Lib;

namespace Tyuiu.MotorinDA.Sprint7.Project.V4.Test;

[TestClass]
public sealed class LibraryJournalTest
{
    private static readonly Book[] Books = [new(1, "Автор", "Книга", 2024, 200m, false, "")];
    private static readonly Reader Reader = new("A-01", "Иванов Иван", "ул. Ленина, 10 \"А\"", "+7 900 000-00-00");
    private static readonly DateOnly Issued = new(2026, 12, 14);
    private static readonly DateOnly Returned = new(2026, 12, 16);

    [TestMethod]
    public void SaveAndLoad_PreservesReadersAndBothDates()
    {
        var directory = Directory.CreateTempSubdirectory("journal-");
        try
        {
            string path = Path.Combine(directory.FullName, "journal.csv");
            var journal = CreateJournal();
            journal.IssueBook(1, Reader.CardNumber, Issued);
            journal.ReturnBook(1, Returned);
            journal.IssueBook(1, Reader.CardNumber, Returned);

            journal.Save(path);
            var reloaded = new LibraryJournal(Books);
            reloaded.Load(path);

            CollectionAssert.AreEqual(new[] { Reader }, reloaded.Readers.ToArray());
            CollectionAssert.AreEqual(journal.Loans.ToArray(), reloaded.Loans.ToArray());
            Assert.AreEqual(Issued, reloaded.Loans[0].IssuedOn);
            Assert.AreEqual(Returned, reloaded.Loans[0].ReturnedOn);
            Assert.IsNull(reloaded.Loans[1].ReturnedOn);
            Assert.IsFalse(reloaded.HasUnsavedChanges);
        }
        finally
        {
            directory.Delete(recursive: true);
        }
    }

    [TestMethod]
    public void IssueAndReturn_RejectDuplicateLoansAndInvalidDates()
    {
        var journal = CreateJournal();
        journal.IssueBook(1, Reader.CardNumber, Issued);

        Assert.ThrowsException<InvalidOperationException>(() => journal.IssueBook(1, Reader.CardNumber, Issued));
        Assert.ThrowsException<InvalidOperationException>(() => journal.ReturnBook(1, Issued.AddDays(-1)));
        Assert.IsNull(journal.Loans.Single().ReturnedOn);

        journal.ReturnBook(1, Returned);
        Assert.ThrowsException<InvalidOperationException>(() => journal.ReturnBook(1, Returned));
        Assert.ThrowsException<InvalidOperationException>(() => journal.IssueBook(1, Reader.CardNumber, Issued));
    }

    [TestMethod]
    public void RegisterAndIssue_RejectDuplicateCardsAndMissingReferences()
    {
        var journal = CreateJournal();

        Assert.ThrowsException<InvalidOperationException>(() =>
            journal.AddReader(Reader with { CardNumber = " a-01 " }));
        Assert.ThrowsException<InvalidOperationException>(() => journal.IssueBook(99, Reader.CardNumber, Issued));
        Assert.ThrowsException<InvalidOperationException>(() => journal.IssueBook(1, "unknown", Issued));
        Assert.AreEqual(0, journal.Loans.Count);
    }

    [TestMethod]
    public void Load_WithWrongCatalogLeavesExistingJournalIntact()
    {
        var directory = Directory.CreateTempSubdirectory("journal-");
        try
        {
            string path = Path.Combine(directory.FullName, "journal.csv");
            var original = CreateJournal();
            original.IssueBook(1, Reader.CardNumber, Issued);
            original.Save(path);

            var wrongCatalog = new LibraryJournal(Array.Empty<Book>());
            Reader existing = Reader with { CardNumber = "B-02" };
            wrongCatalog.AddReader(existing);

            Assert.ThrowsException<InvalidDataException>(() => wrongCatalog.Load(path));
            Assert.AreEqual(existing, wrongCatalog.Readers.Single());
            Assert.IsTrue(wrongCatalog.HasUnsavedChanges);
        }
        finally
        {
            directory.Delete(recursive: true);
        }
    }

    private static LibraryJournal CreateJournal()
    {
        var journal = new LibraryJournal(Books);
        journal.AddReader(Reader);
        return journal;
    }
}
