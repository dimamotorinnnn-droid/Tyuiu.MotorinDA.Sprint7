using Tyuiu.MotorinDA.Sprint7.Project.V4.Lib;

namespace Tyuiu.MotorinDA.Sprint7.Project.V4;

public partial class FormLibrary_MDA : Form
{
    private const string CsvFilter = "Файлы CSV (*.csv)|*.csv";
    private List<Book> books = [];
    private DataGridViewColumn? sortedColumn;
    private SortOrder sortOrder;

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

        dataGridViewBooks_MDA.DataSource = visibleBooks as List<Book> ?? visibleBooks.ToList();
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

    private void OpenBooks_Click(object? sender, EventArgs e)
    {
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
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            MessageBox.Show(this, exception.Message, "Не удалось сохранить каталог",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
