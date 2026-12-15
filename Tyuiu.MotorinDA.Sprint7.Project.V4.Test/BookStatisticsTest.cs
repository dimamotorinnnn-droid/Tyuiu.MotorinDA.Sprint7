using Microsoft.VisualStudio.TestTools.UnitTesting;
using Tyuiu.MotorinDA.Sprint7.Project.V4.Lib;

namespace Tyuiu.MotorinDA.Sprint7.Project.V4.Test;

[TestClass]
public sealed class BookStatisticsTest
{
    [TestMethod]
    public void Calculate_ReturnsPriceStatistics()
    {
        Book[] books =
        [
            new Book(1, "Автор", "Книга 1", 2024, 0m, false, ""),
            new Book(2, "Автор", "Книга 2", 2025, 99.95m, true, ""),
            new Book(3, "Автор", "Книга 3", 2026, 20.05m, true, "")
        ];

        Assert.AreEqual(new BookStatistics(3, 120m, 40m, 0m, 99.95m), BookStatistics.Calculate(books));
    }

    [TestMethod]
    public void Calculate_EmptyCatalogHasNoPriceExtrema()
    {
        Assert.AreEqual(new BookStatistics(0, 0m, null, null, null), BookStatistics.Calculate(Array.Empty<Book>()));
    }
}
