namespace Tyuiu.MotorinDA.Sprint7.Project.V4.Lib;

public sealed class LibraryJournal(IReadOnlyList<Book> books)
{
    private readonly List<Reader> readers = [];
    private readonly List<Loan> loans = [];

    public IReadOnlyList<Reader> Readers => readers.AsReadOnly();
    public IReadOnlyList<Loan> Loans => loans.AsReadOnly();
    public bool HasUnsavedChanges { get; private set; }

    public void AddReader(Reader reader)
    {
        var normalized = new Reader(reader.CardNumber.Trim(), reader.FullName.Trim(),
            reader.Address.Trim(), reader.Phone.Trim());
        if (normalized.CardNumber.Length == 0 || normalized.FullName.Length == 0 ||
            normalized.Address.Length == 0 || normalized.Phone.Length == 0)
        {
            throw new InvalidOperationException("Заполните номер билета, ФИО, адрес и телефон.");
        }

        if (FindReader(normalized.CardNumber) is not null)
        {
            throw new InvalidOperationException("Читатель с таким номером билета уже зарегистрирован.");
        }

        readers.Add(normalized);
        HasUnsavedChanges = true;
    }

    public void IssueBook(int bookId, string cardNumber, DateOnly issuedOn)
    {
        CheckBook(bookId);
        Reader reader = FindReader(cardNumber)
            ?? throw new InvalidOperationException("Читатель не зарегистрирован.");
        if (loans.Any(loan => loan.BookId == bookId &&
            (loan.ReturnedOn is null || loan.ReturnedOn > issuedOn)))
        {
            throw new InvalidOperationException("Книга уже выдана или дата выдачи раньше последнего возврата.");
        }

        int id = loans.Count == 0 ? 1 : checked(loans.Max(loan => loan.Id) + 1);
        loans.Add(new Loan(id, bookId, reader.CardNumber, issuedOn, null));
        HasUnsavedChanges = true;
    }

    public void ReturnBook(int loanId, DateOnly returnedOn)
    {
        int index = loans.FindIndex(loan => loan.Id == loanId);
        if (index < 0 || loans[index].ReturnedOn is not null)
        {
            throw new InvalidOperationException("Выберите выдачу, по которой книгу ещё не вернули.");
        }

        Loan loan = loans[index];
        if (returnedOn < loan.IssuedOn)
        {
            throw new InvalidOperationException("Дата возврата не может быть раньше даты выдачи.");
        }

        loans[index] = loan with { ReturnedOn = returnedOn };
        HasUnsavedChanges = true;
    }

    public void Save(string path)
    {
        JournalCsvStore.Save(path, readers, loans);
        HasUnsavedChanges = false;
    }

    public void Load(string path)
    {
        var (loadedReaders, loadedLoans) = JournalCsvStore.Load(path);
        var candidate = new LibraryJournal(books);
        try
        {
            foreach (Reader reader in loadedReaders)
            {
                candidate.AddReader(reader);
            }

            var loanIds = new HashSet<int>();
            foreach (Loan loan in loadedLoans.OrderBy(loan => loan.IssuedOn).ThenBy(loan => loan.Id))
            {
                candidate.CheckBook(loan.BookId);
                Reader? reader = candidate.FindReader(loan.ReaderCardNumber);
                if (loan.Id <= 0 || !loanIds.Add(loan.Id) || reader is null ||
                    loan.ReturnedOn < loan.IssuedOn ||
                    candidate.loans.Any(previous => previous.BookId == loan.BookId &&
                        (previous.ReturnedOn is null || previous.ReturnedOn > loan.IssuedOn)))
                {
                    throw new InvalidOperationException($"Некорректная запись о выдаче №{loan.Id}.");
                }

                candidate.loans.Add(loan with { ReaderCardNumber = reader.CardNumber });
            }
        }
        catch (InvalidOperationException exception)
        {
            throw new InvalidDataException(exception.Message, exception);
        }

        readers.Clear();
        readers.AddRange(candidate.readers);
        loans.Clear();
        loans.AddRange(candidate.loans.OrderBy(loan => loan.Id));
        HasUnsavedChanges = false;
    }

    private Reader? FindReader(string cardNumber) =>
        readers.Find(reader => string.Equals(reader.CardNumber, cardNumber, StringComparison.OrdinalIgnoreCase));

    private void CheckBook(int bookId)
    {
        if (books.Count(book => book.Id == bookId) != 1)
        {
            throw new InvalidOperationException($"Код книги {bookId} отсутствует в каталоге или встречается несколько раз.");
        }
    }
}
