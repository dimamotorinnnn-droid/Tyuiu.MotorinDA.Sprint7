using Tyuiu.MotorinDA.Sprint7.Project.V4.Lib;

namespace Tyuiu.MotorinDA.Sprint7.Project.V4;

public sealed partial class FormCirculation_MDA : Form
{
    private const string CsvFilter = "Файлы CSV (*.csv)|*.csv";
    private IReadOnlyList<Book> books = [];
    private LibraryJournal journal = new(Array.Empty<Book>());

    public FormCirculation_MDA()
    {
        InitializeComponent();
    }

    public FormCirculation_MDA(IReadOnlyList<Book> books, LibraryJournal journal) : this()
    {
        this.books = books;
        this.journal = journal;
        comboBoxBook_MDA.DisplayMember = nameof(BookChoice.Label);
        comboBoxBook_MDA.DataSource = books.OrderBy(book => book.Title)
            .Select(book => new BookChoice(book.Id, $"[{book.Id}] {book.Title} — {book.Author}")).ToArray();
        comboBoxReader_MDA.DisplayMember = nameof(ReaderChoice.Label);
        RefreshJournal();
    }

    private void AddReader_Click(object? sender, EventArgs e)
    {
        RunOperation(() =>
        {
            journal.AddReader(new Reader(textBoxCard_MDA.Text, textBoxName_MDA.Text,
                textBoxAddress_MDA.Text, textBoxPhone_MDA.Text));
            textBoxCard_MDA.Clear();
            textBoxName_MDA.Clear();
            textBoxAddress_MDA.Clear();
            textBoxPhone_MDA.Clear();
            textBoxCard_MDA.Focus();
            RefreshJournal();
        }, "Не удалось добавить читателя");
    }

    private void IssueBook_Click(object? sender, EventArgs e)
    {
        if (comboBoxBook_MDA.SelectedItem is not BookChoice book ||
            comboBoxReader_MDA.SelectedItem is not ReaderChoice reader)
        {
            MessageBox.Show(this, "Выберите книгу из каталога и зарегистрированного читателя.", "Выдача книги",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        RunOperation(() =>
        {
            journal.IssueBook(book.Id, reader.CardNumber, DateOnly.FromDateTime(dateTimePickerIssue_MDA.Value));
            RefreshJournal();
        }, "Не удалось оформить выдачу");
    }

    private void ReturnBook_Click(object? sender, EventArgs e)
    {
        if (dataGridViewLoans_MDA.CurrentRow?.DataBoundItem is not LoanRow loan)
        {
            return;
        }

        RunOperation(() =>
        {
            journal.ReturnBook(loan.Id, DateOnly.FromDateTime(dateTimePickerReturn_MDA.Value));
            RefreshJournal();
        }, "Не удалось оформить возврат");
    }

    private void CurrentLoan_Changed(object? sender, EventArgs e)
    {
        buttonReturn_MDA.Enabled = dataGridViewLoans_MDA.CurrentRow?.DataBoundItem is LoanRow { ReturnedOn: null };
    }

    private void RefreshJournal()
    {
        string? selectedReader = (comboBoxReader_MDA.SelectedItem as ReaderChoice)?.CardNumber;
        var choices = journal.Readers
            .Select(reader => new ReaderChoice(reader.CardNumber, $"{reader.CardNumber} — {reader.FullName}")).ToArray();
        comboBoxReader_MDA.DataSource = choices;
        if (selectedReader is not null)
        {
            comboBoxReader_MDA.SelectedIndex = Array.FindIndex(choices, choice => choice.CardNumber == selectedReader);
        }

        dataGridViewReaders_MDA.DataSource = journal.Readers.ToArray();
        var titles = books.GroupBy(book => book.Id).ToDictionary(group => group.Key, group => group.First().Title);
        dataGridViewLoans_MDA.DataSource = journal.Loans.OrderByDescending(loan => loan.Id).Select(loan => new LoanRow(
            loan.Id, titles.GetValueOrDefault(loan.BookId, loan.BookId.ToString()), loan.ReaderCardNumber,
            loan.IssuedOn, loan.ReturnedOn)).ToArray();
        buttonIssue_MDA.Enabled = books.Count > 0 && choices.Length > 0;
        CurrentLoan_Changed(this, EventArgs.Empty);
    }

    private void OpenJournal_Click(object? sender, EventArgs e)
    {
        if (journal.HasUnsavedChanges &&
            MessageBox.Show(this, "Открыть другой журнал без сохранения текущих изменений?", "Открытие журнала",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
        {
            return;
        }

        using var openFileDialogJournal_MDA = new OpenFileDialog
        {
            Filter = CsvFilter,
            Title = "Открыть журнал читателей и выдач"
        };
        if (openFileDialogJournal_MDA.ShowDialog(this) == DialogResult.OK)
        {
            RunOperation(() =>
            {
                journal.Load(openFileDialogJournal_MDA.FileName);
                RefreshJournal();
            }, "Не удалось открыть журнал");
        }
    }

    private void SaveJournal_Click(object? sender, EventArgs e)
    {
        using var saveFileDialogJournal_MDA = new SaveFileDialog
        {
            Filter = CsvFilter,
            FileName = "journal.csv",
            DefaultExt = "csv",
            Title = "Сохранить журнал читателей и выдач"
        };
        if (saveFileDialogJournal_MDA.ShowDialog(this) == DialogResult.OK)
        {
            RunOperation(() => journal.Save(saveFileDialogJournal_MDA.FileName), "Не удалось сохранить журнал");
        }
    }

    private void RunOperation(Action action, string errorTitle)
    {
        try
        {
            action();
        }
        catch (Exception exception) when (exception is InvalidOperationException or InvalidDataException or IOException
            or UnauthorizedAccessException or OverflowException)
        {
            MessageBox.Show(this, exception.Message, errorTitle, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private sealed record BookChoice(int Id, string Label);
    private sealed record ReaderChoice(string CardNumber, string Label);
    private sealed record LoanRow(int Id, string BookTitle, string CardNumber, DateOnly IssuedOn, DateOnly? ReturnedOn);
}
