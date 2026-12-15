using System.Globalization;
using Tyuiu.MotorinDA.Sprint7.Project.V4.Lib;

namespace Tyuiu.MotorinDA.Sprint7.Project.V4;

public sealed partial class FormBookEditor_MDA : Form
{
    private readonly int bookId;
    public FormBookEditor_MDA()
    {
        InitializeComponent();
    }

    public FormBookEditor_MDA(Book book, bool isNew) : this()
    {
        bookId = book.Id;
        Text = isNew ? "Добавление книги" : "Редактирование книги";
        textBoxAuthor_MDA.Text = book.Author;
        textBoxTitle_MDA.Text = book.Title;
        textBoxYear_MDA.Text = book.PublicationYear.ToString(CultureInfo.CurrentCulture);
        textBoxPrice_MDA.Text = book.Price.ToString(CultureInfo.CurrentCulture);
        textBoxAnnotation_MDA.Text = book.Annotation;
        checkBoxNewEdition_MDA.Checked = book.IsNewEdition;
    }

    public Book? Result { get; private set; }

    private void AcceptBook_Click(object? sender, EventArgs e)
    {
        string author = textBoxAuthor_MDA.Text.Trim();
        string title = textBoxTitle_MDA.Text.Trim();
        if (author.Length == 0 || title.Length == 0 ||
            !int.TryParse(textBoxYear_MDA.Text, out int year) || year <= 0 ||
            !decimal.TryParse(textBoxPrice_MDA.Text, NumberStyles.Number,
                CultureInfo.CurrentCulture, out decimal price) || price < 0)
        {
            MessageBox.Show(this, "Заполните автора и название. Год должен быть положительным целым числом, цена — неотрицательным числом.",
                "Проверьте данные книги", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        Result = new Book(bookId, author, title, year, price, checkBoxNewEdition_MDA.Checked, textBoxAnnotation_MDA.Text);
        DialogResult = DialogResult.OK;
    }
}
