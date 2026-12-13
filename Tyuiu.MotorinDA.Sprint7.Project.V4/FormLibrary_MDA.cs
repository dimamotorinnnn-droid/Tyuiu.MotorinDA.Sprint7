using Tyuiu.MotorinDA.Sprint7.Project.V4.Lib;

namespace Tyuiu.MotorinDA.Sprint7.Project.V4;

public partial class FormLibrary_MDA : Form
{
    private const string CsvFilter = "Файлы CSV (*.csv)|*.csv";
    private List<Book> books = [];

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
                FillWeight = 85
            },
            CreateBookColumn(nameof(Book.Annotation), "Аннотация", 150));
        dataGridViewBooks_MDA.DataSource = books;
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
            DefaultCellStyle = new DataGridViewCellStyle { Format = format ?? string.Empty }
        };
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
            dataGridViewBooks_MDA.DataSource = books;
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
