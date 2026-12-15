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
        toolStripCatalog_MDA.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dataGridViewBooks_MDA).BeginInit();
        SuspendLayout();

        toolStripCatalog_MDA.Name = "toolStripCatalog_MDA";
        toolStripCatalog_MDA.GripStyle = ToolStripGripStyle.Hidden;
        toolStripCatalog_MDA.Dock = DockStyle.Top;
        toolStripCatalog_MDA.Items.AddRange([
            toolStripButtonOpenBooks_MDA,
            toolStripButtonSaveBooks_MDA,
            toolStripDropDownButtonBooks_MDA,
            toolStripLabelSearchBooks_MDA,
            toolStripTextBoxSearchBooks_MDA,
            toolStripButtonNewEditionsOnly_MDA]);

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
        toolStripDropDownButtonBooks_MDA.DropDownItems.AddRange([
            toolStripMenuItemAddBook_MDA,
            toolStripMenuItemEditBook_MDA,
            toolStripSeparatorBookActions_MDA,
            toolStripMenuItemBookStatistics_MDA,
            toolStripMenuItemEditionChart_MDA]);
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
