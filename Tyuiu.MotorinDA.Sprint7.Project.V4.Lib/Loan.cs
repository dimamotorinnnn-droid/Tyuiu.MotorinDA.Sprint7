namespace Tyuiu.MotorinDA.Sprint7.Project.V4.Lib;

public sealed record Loan(
    int Id,
    int BookId,
    string ReaderCardNumber,
    DateOnly IssuedOn,
    DateOnly? ReturnedOn);
