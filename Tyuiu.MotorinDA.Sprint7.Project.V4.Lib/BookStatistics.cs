namespace Tyuiu.MotorinDA.Sprint7.Project.V4.Lib;

public sealed record BookStatistics(
    int Count,
    decimal TotalPrice,
    decimal? AveragePrice,
    decimal? MinimumPrice,
    decimal? MaximumPrice)
{
    public static BookStatistics Calculate(IEnumerable<Book> books)
    {
        decimal[] prices = books.Select(book => book.Price).ToArray();
        if (prices.Length == 0)
        {
            return new BookStatistics(0, 0m, null, null, null);
        }

        decimal total = prices.Sum();
        return new BookStatistics(prices.Length, total, total / prices.Length, prices.Min(), prices.Max());
    }
}
