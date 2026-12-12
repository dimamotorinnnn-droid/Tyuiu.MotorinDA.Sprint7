namespace Tyuiu.MotorinDA.Sprint7.Project.V4.Lib;

public sealed record Book(
    int Id,
    string Author,
    string Title,
    int PublicationYear,
    decimal Price,
    bool IsNewEdition,
    string Annotation);
