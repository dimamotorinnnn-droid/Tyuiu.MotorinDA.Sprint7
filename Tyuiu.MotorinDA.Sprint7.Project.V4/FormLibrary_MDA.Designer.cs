namespace Tyuiu.MotorinDA.Sprint7.Project.V4;

partial class FormLibrary_MDA
{
    private ToolStrip toolStripCatalog_MDA;
    private ToolStripButton toolStripButtonOpenBooks_MDA;
    private ToolStripButton toolStripButtonSaveBooks_MDA;
    private ToolStripLabel toolStripLabelSearchBooks_MDA;
    private ToolStripTextBox toolStripTextBoxSearchBooks_MDA;
    private ToolStripButton toolStripButtonNewEditionsOnly_MDA;
    private ToolStripDropDownButton toolStripDropDownButtonBooks_MDA;
    private ToolStripMenuItem toolStripMenuItemAddBook_MDA;
    private ToolStripMenuItem toolStripMenuItemEditBook_MDA;
    private ToolStripSeparator toolStripSeparatorBookActions_MDA;
    private ToolStripMenuItem toolStripMenuItemBookStatistics_MDA;
    private ToolStripMenuItem toolStripMenuItemEditionChart_MDA;
    private DataGridView dataGridViewBooks_MDA;
    private DataGridViewTextBoxColumn columnId_MDA;
    private DataGridViewTextBoxColumn columnAuthor_MDA;
    private DataGridViewTextBoxColumn columnTitle_MDA;
    private DataGridViewTextBoxColumn columnPublicationYear_MDA;
    private DataGridViewTextBoxColumn columnPrice_MDA;
    private DataGridViewCheckBoxColumn columnNewEdition_MDA;
    private DataGridViewTextBoxColumn columnAnnotation_MDA;

    private void InitializeComponent()
    {
        toolStripCatalog_MDA = new ToolStrip();
        toolStripButtonOpenBooks_MDA = new ToolStripButton();
        toolStripButtonSaveBooks_MDA = new ToolStripButton();
        toolStripLabelSearchBooks_MDA = new ToolStripLabel();
        toolStripTextBoxSearchBooks_MDA = new ToolStripTextBox();
        toolStripButtonNewEditionsOnly_MDA = new ToolStripButton();
        toolStripDropDownButtonBooks_MDA = new ToolStripDropDownButton();
        toolStripMenuItemAddBook_MDA = new ToolStripMenuItem();
        toolStripMenuItemEditBook_MDA = new ToolStripMenuItem();
        toolStripSeparatorBookActions_MDA = new ToolStripSeparator();
        toolStripMenuItemBookStatistics_MDA = new ToolStripMenuItem();
        toolStripMenuItemEditionChart_MDA = new ToolStripMenuItem();
        dataGridViewBooks_MDA = new DataGridView();
        columnId_MDA = new DataGridViewTextBoxColumn();
        columnAuthor_MDA = new DataGridViewTextBoxColumn();
        columnTitle_MDA = new DataGridViewTextBoxColumn();
        columnPublicationYear_MDA = new DataGridViewTextBoxColumn();
        columnPrice_MDA = new DataGridViewTextBoxColumn();
        columnNewEdition_MDA = new DataGridViewCheckBoxColumn();
        columnAnnotation_MDA = new DataGridViewTextBoxColumn();
        DataGridViewCellStyle priceStyle = new DataGridViewCellStyle();
        toolStripCatalog_MDA.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dataGridViewBooks_MDA).BeginInit();
        SuspendLayout();

        toolStripCatalog_MDA.Name = "toolStripCatalog_MDA";
        toolStripCatalog_MDA.GripStyle = ToolStripGripStyle.Hidden;
        toolStripCatalog_MDA.Dock = DockStyle.Top;
        toolStripCatalog_MDA.Items.AddRange(new ToolStripItem[]
        {
            toolStripButtonOpenBooks_MDA,
            toolStripButtonSaveBooks_MDA,
            toolStripDropDownButtonBooks_MDA,
            toolStripLabelSearchBooks_MDA,
            toolStripTextBoxSearchBooks_MDA,
            toolStripButtonNewEditionsOnly_MDA});

        toolStripButtonOpenBooks_MDA.Name = "toolStripButtonOpenBooks_MDA";
        toolStripButtonOpenBooks_MDA.Text = "Открыть CSV";
        toolStripButtonOpenBooks_MDA.ToolTipText = "Загрузить каталог книг из CSV";
        toolStripButtonOpenBooks_MDA.Click += OpenBooks_Click;

        toolStripButtonSaveBooks_MDA.Name = "toolStripButtonSaveBooks_MDA";
        toolStripButtonSaveBooks_MDA.Text = "Сохранить CSV";
        toolStripButtonSaveBooks_MDA.ToolTipText = "Сохранить открытый каталог в CSV";
        toolStripButtonSaveBooks_MDA.Enabled = false;
        toolStripButtonSaveBooks_MDA.Click += SaveBooks_Click;

        toolStripLabelSearchBooks_MDA.Name = "toolStripLabelSearchBooks_MDA";
        toolStripLabelSearchBooks_MDA.Text = "Поиск";

        toolStripTextBoxSearchBooks_MDA.Name = "toolStripTextBoxSearchBooks_MDA";
        toolStripTextBoxSearchBooks_MDA.AccessibleName = "Поиск по названию или автору";
        toolStripTextBoxSearchBooks_MDA.ToolTipText = "Введите название книги или имя автора";
        toolStripTextBoxSearchBooks_MDA.AutoSize = false;
        toolStripTextBoxSearchBooks_MDA.Width = 180;
        toolStripTextBoxSearchBooks_MDA.TextChanged += BookViewOptions_Changed;

        toolStripButtonNewEditionsOnly_MDA.Name = "toolStripButtonNewEditionsOnly_MDA";
        toolStripButtonNewEditionsOnly_MDA.Text = "Только новые издания";
        toolStripButtonNewEditionsOnly_MDA.CheckOnClick = true;
        toolStripButtonNewEditionsOnly_MDA.CheckedChanged += BookViewOptions_Changed;

        toolStripDropDownButtonBooks_MDA.Name = "toolStripDropDownButtonBooks_MDA";
        toolStripDropDownButtonBooks_MDA.Text = "Книги";
        toolStripDropDownButtonBooks_MDA.ToolTipText = "Действия с каталогом книг";
        toolStripDropDownButtonBooks_MDA.DropDownItems.AddRange(new ToolStripItem[]
        {
            toolStripMenuItemAddBook_MDA,
            toolStripMenuItemEditBook_MDA,
            toolStripSeparatorBookActions_MDA,
            toolStripMenuItemBookStatistics_MDA,
            toolStripMenuItemEditionChart_MDA});
        toolStripDropDownButtonBooks_MDA.DropDownOpening += BookActions_DropDownOpening;

        toolStripMenuItemAddBook_MDA.Name = "toolStripMenuItemAddBook_MDA";
        toolStripMenuItemAddBook_MDA.Text = "Добавить";
        toolStripMenuItemAddBook_MDA.Click += AddBook_Click;

        toolStripMenuItemEditBook_MDA.Name = "toolStripMenuItemEditBook_MDA";
        toolStripMenuItemEditBook_MDA.Text = "Редактировать";
        toolStripMenuItemEditBook_MDA.Click += EditBook_Click;

        toolStripSeparatorBookActions_MDA.Name = "toolStripSeparatorBookActions_MDA";
        toolStripMenuItemBookStatistics_MDA.Name = "toolStripMenuItemBookStatistics_MDA";
        toolStripMenuItemBookStatistics_MDA.Text = "Статистика";
        toolStripMenuItemBookStatistics_MDA.Click += ShowBookStatistics_Click;

        toolStripMenuItemEditionChart_MDA.Name = "toolStripMenuItemEditionChart_MDA";
        toolStripMenuItemEditionChart_MDA.Text = "Диаграмма изданий";
        toolStripMenuItemEditionChart_MDA.Click += ShowEditionChart_Click;

        columnId_MDA.Name = "columnId_MDA";
        columnId_MDA.DataPropertyName = "Id";
        columnId_MDA.HeaderText = "Код";
        columnId_MDA.FillWeight = 45F;
        columnId_MDA.SortMode = DataGridViewColumnSortMode.Programmatic;

        columnAuthor_MDA.Name = "columnAuthor_MDA";
        columnAuthor_MDA.DataPropertyName = "Author";
        columnAuthor_MDA.HeaderText = "Автор";
        columnAuthor_MDA.FillWeight = 90F;
        columnAuthor_MDA.SortMode = DataGridViewColumnSortMode.Programmatic;

        columnTitle_MDA.Name = "columnTitle_MDA";
        columnTitle_MDA.DataPropertyName = "Title";
        columnTitle_MDA.HeaderText = "Название";
        columnTitle_MDA.FillWeight = 130F;
        columnTitle_MDA.SortMode = DataGridViewColumnSortMode.Programmatic;

        columnPublicationYear_MDA.Name = "columnPublicationYear_MDA";
        columnPublicationYear_MDA.DataPropertyName = "PublicationYear";
        columnPublicationYear_MDA.HeaderText = "Год";
        columnPublicationYear_MDA.FillWeight = 45F;
        columnPublicationYear_MDA.SortMode = DataGridViewColumnSortMode.Programmatic;

        columnPrice_MDA.Name = "columnPrice_MDA";
        columnPrice_MDA.DataPropertyName = "Price";
        columnPrice_MDA.HeaderText = "Цена";
        columnPrice_MDA.FillWeight = 55F;
        columnPrice_MDA.SortMode = DataGridViewColumnSortMode.Programmatic;
        priceStyle.Format = "F2";
        columnPrice_MDA.DefaultCellStyle = priceStyle;

        columnNewEdition_MDA.Name = "columnNewEdition_MDA";
        columnNewEdition_MDA.DataPropertyName = "IsNewEdition";
        columnNewEdition_MDA.HeaderText = "Новое издание";
        columnNewEdition_MDA.FillWeight = 85F;
        columnNewEdition_MDA.SortMode = DataGridViewColumnSortMode.Programmatic;

        columnAnnotation_MDA.Name = "columnAnnotation_MDA";
        columnAnnotation_MDA.DataPropertyName = "Annotation";
        columnAnnotation_MDA.HeaderText = "Аннотация";
        columnAnnotation_MDA.FillWeight = 150F;
        columnAnnotation_MDA.SortMode = DataGridViewColumnSortMode.Programmatic;

        dataGridViewBooks_MDA.Columns.AddRange(new DataGridViewColumn[]
        {
            columnId_MDA,
            columnAuthor_MDA,
            columnTitle_MDA,
            columnPublicationYear_MDA,
            columnPrice_MDA,
            columnNewEdition_MDA,
            columnAnnotation_MDA
        });
        dataGridViewBooks_MDA.ColumnHeaderMouseClick += SortBooks_ColumnHeaderMouseClick;
        dataGridViewBooks_MDA.Name = "dataGridViewBooks_MDA";
        dataGridViewBooks_MDA.AccessibleName = "Каталог книг";
        dataGridViewBooks_MDA.AllowUserToAddRows = false;
        dataGridViewBooks_MDA.AllowUserToDeleteRows = false;
        dataGridViewBooks_MDA.AutoGenerateColumns = false;
        dataGridViewBooks_MDA.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dataGridViewBooks_MDA.Dock = DockStyle.Fill;
        dataGridViewBooks_MDA.ReadOnly = true;
        dataGridViewBooks_MDA.RowHeadersVisible = false;
        dataGridViewBooks_MDA.MultiSelect = false;
        dataGridViewBooks_MDA.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(800, 450);
        Name = "FormLibrary_MDA";
        Text = "Библиотека";
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(560, 360);
        Controls.Add(dataGridViewBooks_MDA);
        Controls.Add(toolStripCatalog_MDA);
        toolStripCatalog_MDA.ResumeLayout(false);
        toolStripCatalog_MDA.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dataGridViewBooks_MDA).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }
}
