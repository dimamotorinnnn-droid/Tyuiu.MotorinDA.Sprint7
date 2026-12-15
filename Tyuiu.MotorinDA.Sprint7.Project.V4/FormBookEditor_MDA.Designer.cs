namespace Tyuiu.MotorinDA.Sprint7.Project.V4;

partial class FormBookEditor_MDA
{
    private TableLayoutPanel tableLayoutPanelBookFields_MDA;
    private Label labelAuthor_MDA;
    private TextBox textBoxAuthor_MDA;
    private Label labelTitle_MDA;
    private TextBox textBoxTitle_MDA;
    private Label labelYear_MDA;
    private TextBox textBoxYear_MDA;
    private Label labelPrice_MDA;
    private TextBox textBoxPrice_MDA;
    private Label labelAnnotation_MDA;
    private TextBox textBoxAnnotation_MDA;
    private CheckBox checkBoxNewEdition_MDA;
    private FlowLayoutPanel flowLayoutPanelBookActions_MDA;
    private Button buttonSaveBook_MDA;
    private Button buttonCancelEdit_MDA;

    private void InitializeComponent()
    {
        tableLayoutPanelBookFields_MDA = new TableLayoutPanel();
        labelAuthor_MDA = new Label();
        textBoxAuthor_MDA = new TextBox();
        labelTitle_MDA = new Label();
        textBoxTitle_MDA = new TextBox();
        labelYear_MDA = new Label();
        textBoxYear_MDA = new TextBox();
        labelPrice_MDA = new Label();
        textBoxPrice_MDA = new TextBox();
        labelAnnotation_MDA = new Label();
        textBoxAnnotation_MDA = new TextBox();
        checkBoxNewEdition_MDA = new CheckBox();
        flowLayoutPanelBookActions_MDA = new FlowLayoutPanel();
        buttonSaveBook_MDA = new Button();
        buttonCancelEdit_MDA = new Button();
        tableLayoutPanelBookFields_MDA.SuspendLayout();
        flowLayoutPanelBookActions_MDA.SuspendLayout();
        SuspendLayout();

        tableLayoutPanelBookFields_MDA.Name = "tableLayoutPanelBookFields_MDA";
        tableLayoutPanelBookFields_MDA.Dock = DockStyle.Fill;
        tableLayoutPanelBookFields_MDA.Padding = new Padding(12);
        tableLayoutPanelBookFields_MDA.ColumnCount = 2;
        tableLayoutPanelBookFields_MDA.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        tableLayoutPanelBookFields_MDA.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tableLayoutPanelBookFields_MDA.RowCount = 7;
        tableLayoutPanelBookFields_MDA.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tableLayoutPanelBookFields_MDA.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tableLayoutPanelBookFields_MDA.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tableLayoutPanelBookFields_MDA.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tableLayoutPanelBookFields_MDA.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tableLayoutPanelBookFields_MDA.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tableLayoutPanelBookFields_MDA.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        tableLayoutPanelBookFields_MDA.Controls.Add(labelAuthor_MDA, 0, 0);
        tableLayoutPanelBookFields_MDA.Controls.Add(textBoxAuthor_MDA, 1, 0);
        tableLayoutPanelBookFields_MDA.Controls.Add(labelTitle_MDA, 0, 1);
        tableLayoutPanelBookFields_MDA.Controls.Add(textBoxTitle_MDA, 1, 1);
        tableLayoutPanelBookFields_MDA.Controls.Add(labelYear_MDA, 0, 2);
        tableLayoutPanelBookFields_MDA.Controls.Add(textBoxYear_MDA, 1, 2);
        tableLayoutPanelBookFields_MDA.Controls.Add(labelPrice_MDA, 0, 3);
        tableLayoutPanelBookFields_MDA.Controls.Add(textBoxPrice_MDA, 1, 3);
        tableLayoutPanelBookFields_MDA.Controls.Add(checkBoxNewEdition_MDA, 1, 4);
        tableLayoutPanelBookFields_MDA.Controls.Add(labelAnnotation_MDA, 0, 5);
        tableLayoutPanelBookFields_MDA.Controls.Add(textBoxAnnotation_MDA, 1, 5);
        tableLayoutPanelBookFields_MDA.Controls.Add(flowLayoutPanelBookActions_MDA, 1, 6);

        labelAuthor_MDA.Name = "labelAuthor_MDA";
        labelAuthor_MDA.Text = "Автор";
        labelAuthor_MDA.AutoSize = true;
        labelAuthor_MDA.Anchor = AnchorStyles.Left;
        labelAuthor_MDA.TabIndex = 0;
        textBoxAuthor_MDA.Name = "textBoxAuthor_MDA";
        textBoxAuthor_MDA.AccessibleName = "Автор";
        textBoxAuthor_MDA.Dock = DockStyle.Fill;
        textBoxAuthor_MDA.TabIndex = 1;

        labelTitle_MDA.Name = "labelTitle_MDA";
        labelTitle_MDA.Text = "Название";
        labelTitle_MDA.AutoSize = true;
        labelTitle_MDA.Anchor = AnchorStyles.Left;
        labelTitle_MDA.TabIndex = 2;
        textBoxTitle_MDA.Name = "textBoxTitle_MDA";
        textBoxTitle_MDA.AccessibleName = "Название";
        textBoxTitle_MDA.Dock = DockStyle.Fill;
        textBoxTitle_MDA.TabIndex = 3;

        labelYear_MDA.Name = "labelYear_MDA";
        labelYear_MDA.Text = "Год издания";
        labelYear_MDA.AutoSize = true;
        labelYear_MDA.Anchor = AnchorStyles.Left;
        labelYear_MDA.TabIndex = 4;
        textBoxYear_MDA.Name = "textBoxYear_MDA";
        textBoxYear_MDA.AccessibleName = "Год издания";
        textBoxYear_MDA.Dock = DockStyle.Fill;
        textBoxYear_MDA.TabIndex = 5;

        labelPrice_MDA.Name = "labelPrice_MDA";
        labelPrice_MDA.Text = "Цена";
        labelPrice_MDA.AutoSize = true;
        labelPrice_MDA.Anchor = AnchorStyles.Left;
        labelPrice_MDA.TabIndex = 6;
        textBoxPrice_MDA.Name = "textBoxPrice_MDA";
        textBoxPrice_MDA.AccessibleName = "Цена";
        textBoxPrice_MDA.Dock = DockStyle.Fill;
        textBoxPrice_MDA.TabIndex = 7;

        labelAnnotation_MDA.Name = "labelAnnotation_MDA";
        labelAnnotation_MDA.Text = "Аннотация";
        labelAnnotation_MDA.AutoSize = true;
        labelAnnotation_MDA.Anchor = AnchorStyles.Left;
        labelAnnotation_MDA.TabIndex = 10;
        textBoxAnnotation_MDA.Name = "textBoxAnnotation_MDA";
        textBoxAnnotation_MDA.AccessibleName = "Аннотация";
        textBoxAnnotation_MDA.Dock = DockStyle.Fill;
        textBoxAnnotation_MDA.TabIndex = 11;
        textBoxAnnotation_MDA.Multiline = true;
        textBoxAnnotation_MDA.ScrollBars = ScrollBars.Vertical;

        checkBoxNewEdition_MDA.Name = "checkBoxNewEdition_MDA";
        checkBoxNewEdition_MDA.Text = "Новое издание";
        checkBoxNewEdition_MDA.AutoSize = true;
        checkBoxNewEdition_MDA.TabIndex = 8;

        flowLayoutPanelBookActions_MDA.Name = "flowLayoutPanelBookActions_MDA";
        flowLayoutPanelBookActions_MDA.AutoSize = true;
        flowLayoutPanelBookActions_MDA.WrapContents = false;
        flowLayoutPanelBookActions_MDA.Dock = DockStyle.Right;
        flowLayoutPanelBookActions_MDA.TabIndex = 12;
        flowLayoutPanelBookActions_MDA.Controls.Add(buttonSaveBook_MDA);
        flowLayoutPanelBookActions_MDA.Controls.Add(buttonCancelEdit_MDA);

        buttonSaveBook_MDA.Name = "buttonSaveBook_MDA";
        buttonSaveBook_MDA.Text = "Готово";
        buttonSaveBook_MDA.AutoSize = true;
        buttonSaveBook_MDA.Click += AcceptBook_Click;
        buttonCancelEdit_MDA.Name = "buttonCancelEdit_MDA";
        buttonCancelEdit_MDA.Text = "Отмена";
        buttonCancelEdit_MDA.AutoSize = true;
        buttonCancelEdit_MDA.DialogResult = DialogResult.Cancel;
        buttonCancelEdit_MDA.TabIndex = 1;

        AcceptButton = buttonSaveBook_MDA;
        CancelButton = buttonCancelEdit_MDA;
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(480, 300);
        MinimumSize = new Size(390, 320);
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "FormBookEditor_MDA";
        Text = "Карточка книги";
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Controls.Add(tableLayoutPanelBookFields_MDA);
        flowLayoutPanelBookActions_MDA.ResumeLayout(false);
        flowLayoutPanelBookActions_MDA.PerformLayout();
        tableLayoutPanelBookFields_MDA.ResumeLayout(false);
        tableLayoutPanelBookFields_MDA.PerformLayout();
        ResumeLayout(false);
    }
}
