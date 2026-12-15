using Tyuiu.MotorinDA.Sprint7.Project.V4.Lib;

namespace Tyuiu.MotorinDA.Sprint7.Project.V4;

public partial class FormLibrary_MDA : Form
{
    private const string CsvFilter = "Файлы CSV (*.csv)|*.csv";
    private List<Book> books = [];
    private DataGridViewColumn? sortedColumn;
    private SortOrder sortOrder;
    private bool hasUnsavedChanges;

    public FormLibrary_MDA()
    {
        InitializeComponent();
        dataGridViewBooks_MDA.Columns.AddRange(
            CreateBookColumn(nameof(Book.Id), "Код", 45),
            CreateBookColumn(nameof(Book.Author), "Автор", 90),
            CreateBookColumn(nameof(Book.Title), "Название", 130),
            CreateBookColumn(nameof(Book.PublicationYear), "Год", 45),
            CreateBookColumn(nameof(Book.Price), "Цена", 55, "F2"),
            new DataGridViewCheckBoxColumn
            {
                Name = "columnNewEdition_MDA",
                DataPropertyName = nameof(Book.IsNewEdition),
                HeaderText = "Новое издание",
                SortMode = DataGridViewColumnSortMode.Programmatic,
                FillWeight = 85
            },
            CreateBookColumn(nameof(Book.Annotation), "Аннотация", 150));
        dataGridViewBooks_MDA.DataSource = books;
        dataGridViewBooks_MDA.ColumnHeaderMouseClick += SortBooks_ColumnHeaderMouseClick;
    }

    private static DataGridViewTextBoxColumn CreateBookColumn(
        string property, string title, float weight, string? format = null)
    {
        return new DataGridViewTextBoxColumn
        {
            Name = $"column{property}_MDA",
            DataPropertyName = property,
            HeaderText = title,
            FillWeight = weight,
            SortMode = DataGridViewColumnSortMode.Programmatic,
            DefaultCellStyle = new DataGridViewCellStyle { Format = format ?? string.Empty }
        };
    }

    private void BookViewOptions_Changed(object? sender, EventArgs e)
    {
        RefreshBookGrid();
    }

    private void RefreshBookGrid()
    {
        string query = toolStripTextBoxSearchBooks_MDA.Text.Trim();
        IEnumerable<Book> visibleBooks = books;
        if (query.Length > 0)
        {
            visibleBooks = visibleBooks.Where(book =>
                book.Title.Contains(query, StringComparison.CurrentCultureIgnoreCase) ||
                book.Author.Contains(query, StringComparison.CurrentCultureIgnoreCase));
        }

        if (toolStripButtonNewEditionsOnly_MDA.Checked)
        {
            visibleBooks = visibleBooks.Where(book => book.IsNewEdition);
        }

        if (sortedColumn is { } column)
        {
            Func<Book, IComparable> sortKey = column.DataPropertyName switch
            {
                nameof(Book.Id) => book => book.Id,
                nameof(Book.Author) => book => book.Author,
                nameof(Book.Title) => book => book.Title,
                nameof(Book.PublicationYear) => book => book.PublicationYear,
                nameof(Book.Price) => book => book.Price,
                nameof(Book.IsNewEdition) => book => book.IsNewEdition,
                nameof(Book.Annotation) => book => book.Annotation,
                _ => throw new InvalidOperationException("Неизвестный столбец каталога.")
            };

            visibleBooks = sortOrder == SortOrder.Ascending
                ? visibleBooks.OrderBy(sortKey)
                : visibleBooks.OrderByDescending(sortKey);
        }

        dataGridViewBooks_MDA.DataSource = visibleBooks.ToList();
        if (sortedColumn is not null)
        {
            sortedColumn.HeaderCell.SortGlyphDirection = sortOrder;
        }
    }

    private void SortBooks_ColumnHeaderMouseClick(object? sender, DataGridViewCellMouseEventArgs e)
    {
        if (e.Button != MouseButtons.Left || e.ColumnIndex < 0)
        {
            return;
        }

        DataGridViewColumn column = dataGridViewBooks_MDA.Columns[e.ColumnIndex];
        if (sortedColumn is not null && sortedColumn != column)
        {
            sortedColumn.HeaderCell.SortGlyphDirection = SortOrder.None;
        }

        sortOrder = sortedColumn == column && sortOrder == SortOrder.Ascending
            ? SortOrder.Descending
            : SortOrder.Ascending;
        sortedColumn = column;
        RefreshBookGrid();
    }

    private void AddBook_Click(object? sender, EventArgs e)
    {
        var usedIds = books.Select(book => book.Id).ToHashSet();
        int id = 1;
        while (usedIds.Contains(id))
        {
            id++;
        }

        using var formBookEditor_MDA = new FormBookEditor_MDA(new Book(id, "", "", DateTime.Today.Year, 0m, false, ""), isNew: true);
        if (formBookEditor_MDA.ShowDialog(this) == DialogResult.OK && formBookEditor_MDA.Result is { } book)
        {
            books.Add(book);
            hasUnsavedChanges = true;
            RefreshBookGrid();
            toolStripButtonSaveBooks_MDA.Enabled = true;
        }
    }

    private void EditBook_Click(object? sender, EventArgs e)
    {
        if (dataGridViewBooks_MDA.CurrentRow?.DataBoundItem is not Book current)
        {
            return;
        }

        int index = books.FindIndex(book => ReferenceEquals(book, current));
        using var formBookEditor_MDA = new FormBookEditor_MDA(current, isNew: false);
        if (formBookEditor_MDA.ShowDialog(this) == DialogResult.OK && formBookEditor_MDA.Result is { } book)
        {
            books[index] = book;
            hasUnsavedChanges = true;
            RefreshBookGrid();
        }
    }

    private void ShowEditionChart_Click(object? sender, EventArgs e)
    {
        int newEditions = books.Count(book => book.IsNewEdition);
        using var formEditionChart_MDA = new FormEditionChart_MDA(newEditions, books.Count - newEditions);
        formEditionChart_MDA.ShowDialog(this);
    }

    private void ShowBookStatistics_Click(object? sender, EventArgs e)
    {
        BookStatistics statistics;
        try
        {
            statistics = BookStatistics.Calculate(books);
        }
        catch (OverflowException)
        {
            MessageBox.Show(this, "Общая стоимость превышает допустимый диапазон.",
                "Статистика каталога", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        string message = statistics.Count == 0
            ? "В каталоге пока нет книг."
            : $"Книг: {statistics.Count}\n" +
              $"Общая стоимость: {statistics.TotalPrice:N2}\n" +
              $"Средняя цена: {statistics.AveragePrice:N2}\n" +
              $"Минимальная цена: {statistics.MinimumPrice:N2}\n" +
              $"Максимальная цена: {statistics.MaximumPrice:N2}";
        MessageBox.Show(this, message, "Статистика каталога", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void BookActions_DropDownOpening(object? sender, EventArgs e)
    {
        toolStripMenuItemEditBook_MDA.Enabled = dataGridViewBooks_MDA.CurrentRow?.DataBoundItem is Book;
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        if (hasUnsavedChanges && e.CloseReason == CloseReason.UserClosing && !ConfirmDiscardChanges())
        {
            e.Cancel = true;
        }

        base.OnFormClosing(e);
    }

    private bool ConfirmDiscardChanges()
    {
        return MessageBox.Show(this, "В каталоге есть несохранённые изменения. Продолжить без сохранения?",
            "Несохранённые изменения", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2)
            == DialogResult.Yes;
    }

    private void OpenBooks_Click(object? sender, EventArgs e)
    {
        if (hasUnsavedChanges && !ConfirmDiscardChanges())
        {
            return;
        }

        using var openFileDialogBooks_MDA = new OpenFileDialog
        {
            Filter = CsvFilter,
            Title = "Открыть каталог книг"
        };

        if (openFileDialogBooks_MDA.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        try
        {
            books = BookCsvStore.Load(openFileDialogBooks_MDA.FileName);
            hasUnsavedChanges = false;
            RefreshBookGrid();
            toolStripButtonSaveBooks_MDA.Enabled = true;
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or InvalidDataException)
        {
            MessageBox.Show(this, exception.Message, "Не удалось открыть каталог",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void SaveBooks_Click(object? sender, EventArgs e)
    {
        using var saveFileDialogBooks_MDA = new SaveFileDialog
        {
            Filter = CsvFilter,
            DefaultExt = "csv",
            FileName = "books.csv",
            Title = "Сохранить каталог книг"
        };

        if (saveFileDialogBooks_MDA.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        try
        {
            BookCsvStore.Save(saveFileDialogBooks_MDA.FileName, books);
            hasUnsavedChanges = false;
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            MessageBox.Show(this, exception.Message, "Не удалось сохранить каталог",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
