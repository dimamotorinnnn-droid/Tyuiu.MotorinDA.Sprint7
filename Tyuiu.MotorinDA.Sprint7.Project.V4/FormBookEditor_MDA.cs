using System.Globalization;
using Tyuiu.MotorinDA.Sprint7.Project.V4.Lib;

namespace Tyuiu.MotorinDA.Sprint7.Project.V4;

internal sealed class FormBookEditor_MDA : Form
{
    private readonly int bookId;
    private readonly TextBox textBoxAuthor_MDA = new() { Name = "textBoxAuthor_MDA" };
    private readonly TextBox textBoxTitle_MDA = new() { Name = "textBoxTitle_MDA" };
    private readonly TextBox textBoxYear_MDA = new() { Name = "textBoxYear_MDA" };
    private readonly TextBox textBoxPrice_MDA = new() { Name = "textBoxPrice_MDA" };
    private readonly TextBox textBoxAnnotation_MDA = new()
    {
        Name = "textBoxAnnotation_MDA",
        Multiline = true,
        ScrollBars = ScrollBars.Vertical
    };
    private readonly CheckBox checkBoxNewEdition_MDA = new()
    {
        Name = "checkBoxNewEdition_MDA",
        AutoSize = true,
        Text = "Новое издание"
    };

    public FormBookEditor_MDA(Book book, bool isNew)
    {
        bookId = book.Id;
        Name = nameof(FormBookEditor_MDA);
        Text = isNew ? "Добавление книги" : "Редактирование книги";
        StartPosition = FormStartPosition.CenterParent;
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(480, 300);
        MinimumSize = new Size(390, 320);
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = false;

        textBoxAuthor_MDA.Text = book.Author;
        textBoxTitle_MDA.Text = book.Title;
        textBoxYear_MDA.Text = book.PublicationYear.ToString(CultureInfo.CurrentCulture);
        textBoxPrice_MDA.Text = book.Price.ToString(CultureInfo.CurrentCulture);
        textBoxAnnotation_MDA.Text = book.Annotation;
        checkBoxNewEdition_MDA.Checked = book.IsNewEdition;

        var tableLayoutPanelBookFields_MDA = new TableLayoutPanel
        {
            Name = "tableLayoutPanelBookFields_MDA",
            Dock = DockStyle.Fill,
            Padding = new Padding(12),
            ColumnCount = 2,
            RowCount = 7
        };
        tableLayoutPanelBookFields_MDA.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        tableLayoutPanelBookFields_MDA.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        AddField(tableLayoutPanelBookFields_MDA, 0, "Автор", textBoxAuthor_MDA);
        AddField(tableLayoutPanelBookFields_MDA, 1, "Название", textBoxTitle_MDA);
        AddField(tableLayoutPanelBookFields_MDA, 2, "Год издания", textBoxYear_MDA);
        AddField(tableLayoutPanelBookFields_MDA, 3, "Цена", textBoxPrice_MDA);
        tableLayoutPanelBookFields_MDA.Controls.Add(checkBoxNewEdition_MDA, 1, 4);
        AddField(tableLayoutPanelBookFields_MDA, 5, "Аннотация", textBoxAnnotation_MDA);

        for (int row = 0; row < tableLayoutPanelBookFields_MDA.RowCount; row++)
        {
            tableLayoutPanelBookFields_MDA.RowStyles.Add(row == 5
                ? new RowStyle(SizeType.Percent, 100)
                : new RowStyle(SizeType.AutoSize));
        }

        var buttonSaveBook_MDA = new Button { Name = "buttonSaveBook_MDA", Text = "Готово", AutoSize = true };
        buttonSaveBook_MDA.Click += AcceptBook_Click;
        var buttonCancelEdit_MDA = new Button
        {
            Name = "buttonCancelEdit_MDA",
            Text = "Отмена",
            DialogResult = DialogResult.Cancel,
            AutoSize = true
        };
        var flowLayoutPanelBookActions_MDA = new FlowLayoutPanel
        {
            Name = "flowLayoutPanelBookActions_MDA",
            AutoSize = true,
            WrapContents = false,
            Dock = DockStyle.Right
        };
        flowLayoutPanelBookActions_MDA.Controls.AddRange([buttonSaveBook_MDA, buttonCancelEdit_MDA]);
        tableLayoutPanelBookFields_MDA.Controls.Add(flowLayoutPanelBookActions_MDA, 1, 6);
        AcceptButton = buttonSaveBook_MDA;
        CancelButton = buttonCancelEdit_MDA;
        Controls.Add(tableLayoutPanelBookFields_MDA);
    }

    public Book? Result { get; private set; }

    private static void AddField(TableLayoutPanel panel, int row, string label, TextBox input)
    {
        panel.Controls.Add(new Label
        {
            Name = input.Name.Replace("textBox", "label"),
            Text = label,
            AutoSize = true,
            Anchor = AnchorStyles.Left
        }, 0, row);
        input.AccessibleName = label;
        input.Dock = DockStyle.Fill;
        panel.Controls.Add(input, 1, row);
    }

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
