namespace Tyuiu.MotorinDA.Sprint7.Project.V4;

partial class FormCirculation_MDA
{
    private ToolStrip toolStripJournal_MDA;
    private ToolStripButton toolStripButtonOpenJournal_MDA;
    private ToolStripButton toolStripButtonSaveJournal_MDA;
    private TabControl tabControlJournal_MDA;
    private TabPage tabPageReaders_MDA;
    private TabPage tabPageLoans_MDA;
    private TableLayoutPanel tableLayoutPanelReader_MDA;
    private TableLayoutPanel tableLayoutPanelLoan_MDA;
    private Label labelCard_MDA;
    private TextBox textBoxCard_MDA;
    private Label labelName_MDA;
    private TextBox textBoxName_MDA;
    private Label labelAddress_MDA;
    private TextBox textBoxAddress_MDA;
    private Label labelPhone_MDA;
    private TextBox textBoxPhone_MDA;
    private Button buttonAddReader_MDA;
    private Label labelBook_MDA;
    private Label labelLoanReader_MDA;
    private Label labelIssueDate_MDA;
    private ComboBox comboBoxBook_MDA;
    private ComboBox comboBoxReader_MDA;
    private DateTimePicker dateTimePickerIssue_MDA;
    private Button buttonIssue_MDA;
    private FlowLayoutPanel flowLayoutPanelReturn_MDA;
    private Label labelReturnDate_MDA;
    private DateTimePicker dateTimePickerReturn_MDA;
    private Button buttonReturn_MDA;
    private DataGridView dataGridViewReaders_MDA;
    private DataGridView dataGridViewLoans_MDA;
    private DataGridViewTextBoxColumn columnReaderCardNumber_MDA;
    private DataGridViewTextBoxColumn columnReaderFullName_MDA;
    private DataGridViewTextBoxColumn columnReaderAddress_MDA;
    private DataGridViewTextBoxColumn columnReaderPhone_MDA;
    private DataGridViewTextBoxColumn columnLoanBookTitle_MDA;
    private DataGridViewTextBoxColumn columnLoanCardNumber_MDA;
    private DataGridViewTextBoxColumn columnLoanIssuedOn_MDA;
    private DataGridViewTextBoxColumn columnLoanReturnedOn_MDA;

    private void InitializeComponent()
    {
        toolStripJournal_MDA = new ToolStrip();
        toolStripButtonOpenJournal_MDA = new ToolStripButton();
        toolStripButtonSaveJournal_MDA = new ToolStripButton();
        tabControlJournal_MDA = new TabControl();
        tabPageReaders_MDA = new TabPage();
        tabPageLoans_MDA = new TabPage();
        tableLayoutPanelReader_MDA = new TableLayoutPanel();
        tableLayoutPanelLoan_MDA = new TableLayoutPanel();
        labelCard_MDA = new Label();
        textBoxCard_MDA = new TextBox();
        labelName_MDA = new Label();
        textBoxName_MDA = new TextBox();
        labelAddress_MDA = new Label();
        textBoxAddress_MDA = new TextBox();
        labelPhone_MDA = new Label();
        textBoxPhone_MDA = new TextBox();
        buttonAddReader_MDA = new Button();
        labelBook_MDA = new Label();
        labelLoanReader_MDA = new Label();
        labelIssueDate_MDA = new Label();
        comboBoxBook_MDA = new ComboBox();
        comboBoxReader_MDA = new ComboBox();
        dateTimePickerIssue_MDA = new DateTimePicker();
        buttonIssue_MDA = new Button();
        flowLayoutPanelReturn_MDA = new FlowLayoutPanel();
        labelReturnDate_MDA = new Label();
        dateTimePickerReturn_MDA = new DateTimePicker();
        buttonReturn_MDA = new Button();
        dataGridViewReaders_MDA = new DataGridView();
        dataGridViewLoans_MDA = new DataGridView();
        columnReaderCardNumber_MDA = new DataGridViewTextBoxColumn();
        columnReaderFullName_MDA = new DataGridViewTextBoxColumn();
        columnReaderAddress_MDA = new DataGridViewTextBoxColumn();
        columnReaderPhone_MDA = new DataGridViewTextBoxColumn();
        columnLoanBookTitle_MDA = new DataGridViewTextBoxColumn();
        columnLoanCardNumber_MDA = new DataGridViewTextBoxColumn();
        columnLoanIssuedOn_MDA = new DataGridViewTextBoxColumn();
        columnLoanReturnedOn_MDA = new DataGridViewTextBoxColumn();
        toolStripJournal_MDA.SuspendLayout();
        tabControlJournal_MDA.SuspendLayout();
        tabPageReaders_MDA.SuspendLayout();
        tabPageLoans_MDA.SuspendLayout();
        tableLayoutPanelReader_MDA.SuspendLayout();
        tableLayoutPanelLoan_MDA.SuspendLayout();
        flowLayoutPanelReturn_MDA.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dataGridViewReaders_MDA).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dataGridViewLoans_MDA).BeginInit();
        SuspendLayout();

        toolStripJournal_MDA.Name = "toolStripJournal_MDA";
        toolStripJournal_MDA.Dock = DockStyle.Top;

        toolStripButtonOpenJournal_MDA.Name = "toolStripButtonOpenJournal_MDA";
        toolStripButtonOpenJournal_MDA.Text = "Открыть журнал";
        toolStripButtonOpenJournal_MDA.ToolTipText = "Загрузить читателей и выдачи из CSV";
        toolStripButtonOpenJournal_MDA.Click += OpenJournal_Click;

        toolStripButtonSaveJournal_MDA.Name = "toolStripButtonSaveJournal_MDA";
        toolStripButtonSaveJournal_MDA.Text = "Сохранить журнал";
        toolStripButtonSaveJournal_MDA.ToolTipText = "Сохранить читателей и выдачи в CSV";
        toolStripButtonSaveJournal_MDA.Click += SaveJournal_Click;

        tabControlJournal_MDA.Name = "tabControlJournal_MDA";
        tabControlJournal_MDA.Dock = DockStyle.Fill;

        tabPageReaders_MDA.Name = "tabPageReaders_MDA";
        tabPageReaders_MDA.Text = "Читатели";
        tabPageReaders_MDA.Padding = new Padding(8);

        tabPageLoans_MDA.Name = "tabPageLoans_MDA";
        tabPageLoans_MDA.Text = "Выдачи и возвраты";
        tabPageLoans_MDA.Padding = new Padding(8);

        tableLayoutPanelReader_MDA.Name = "tableLayoutPanelReader_MDA";
        tableLayoutPanelReader_MDA.Dock = DockStyle.Top;
        tableLayoutPanelReader_MDA.AutoSize = true;
        tableLayoutPanelReader_MDA.ColumnCount = 4;
        tableLayoutPanelReader_MDA.RowCount = 3;

        tableLayoutPanelLoan_MDA.Name = "tableLayoutPanelLoan_MDA";
        tableLayoutPanelLoan_MDA.Dock = DockStyle.Top;
        tableLayoutPanelLoan_MDA.AutoSize = true;
        tableLayoutPanelLoan_MDA.ColumnCount = 4;
        tableLayoutPanelLoan_MDA.RowCount = 2;

        labelCard_MDA.Name = "labelCard_MDA";
        labelCard_MDA.Text = "Номер билета";
        labelCard_MDA.Anchor = AnchorStyles.Left;
        labelCard_MDA.AutoSize = true;

        textBoxCard_MDA.Name = "textBoxCard_MDA";
        textBoxCard_MDA.AccessibleName = "Номер билета";
        textBoxCard_MDA.Dock = DockStyle.Fill;

        labelName_MDA.Name = "labelName_MDA";
        labelName_MDA.Text = "ФИО";
        labelName_MDA.Anchor = AnchorStyles.Left;
        labelName_MDA.AutoSize = true;

        textBoxName_MDA.Name = "textBoxName_MDA";
        textBoxName_MDA.AccessibleName = "ФИО";
        textBoxName_MDA.Dock = DockStyle.Fill;

        labelAddress_MDA.Name = "labelAddress_MDA";
        labelAddress_MDA.Text = "Адрес";
        labelAddress_MDA.Anchor = AnchorStyles.Left;
        labelAddress_MDA.AutoSize = true;

        textBoxAddress_MDA.Name = "textBoxAddress_MDA";
        textBoxAddress_MDA.AccessibleName = "Адрес";
        textBoxAddress_MDA.Dock = DockStyle.Fill;

        labelPhone_MDA.Name = "labelPhone_MDA";
        labelPhone_MDA.Text = "Телефон";
        labelPhone_MDA.Anchor = AnchorStyles.Left;
        labelPhone_MDA.AutoSize = true;

        textBoxPhone_MDA.Name = "textBoxPhone_MDA";
        textBoxPhone_MDA.AccessibleName = "Телефон";
        textBoxPhone_MDA.Dock = DockStyle.Fill;

        buttonAddReader_MDA.Name = "buttonAddReader_MDA";
        buttonAddReader_MDA.Text = "Добавить читателя";
        buttonAddReader_MDA.AutoSize = true;
        buttonAddReader_MDA.Anchor = AnchorStyles.Right;
        buttonAddReader_MDA.Click += AddReader_Click;

        labelBook_MDA.Name = "labelBook_MDA";
        labelBook_MDA.Text = "Книга";
        labelBook_MDA.Anchor = AnchorStyles.Left;
        labelBook_MDA.AutoSize = true;

        labelLoanReader_MDA.Name = "labelLoanReader_MDA";
        labelLoanReader_MDA.Text = "Читатель";
        labelLoanReader_MDA.Anchor = AnchorStyles.Left;
        labelLoanReader_MDA.AutoSize = true;

        labelIssueDate_MDA.Name = "labelIssueDate_MDA";
        labelIssueDate_MDA.Text = "Дата выдачи";
        labelIssueDate_MDA.Anchor = AnchorStyles.Left;
        labelIssueDate_MDA.AutoSize = true;

        comboBoxBook_MDA.Name = "comboBoxBook_MDA";
        comboBoxBook_MDA.AccessibleName = "Книга";
        comboBoxBook_MDA.Dock = DockStyle.Fill;
        comboBoxBook_MDA.DropDownStyle = ComboBoxStyle.DropDownList;

        comboBoxReader_MDA.Name = "comboBoxReader_MDA";
        comboBoxReader_MDA.AccessibleName = "Читатель";
        comboBoxReader_MDA.Dock = DockStyle.Fill;
        comboBoxReader_MDA.DropDownStyle = ComboBoxStyle.DropDownList;

        dateTimePickerIssue_MDA.Name = "dateTimePickerIssue_MDA";
        dateTimePickerIssue_MDA.AccessibleName = "Дата выдачи";
        dateTimePickerIssue_MDA.Dock = DockStyle.Fill;
        dateTimePickerIssue_MDA.Format = DateTimePickerFormat.Short;

        buttonIssue_MDA.Name = "buttonIssue_MDA";
        buttonIssue_MDA.Text = "Выдать книгу";
        buttonIssue_MDA.AutoSize = true;
        buttonIssue_MDA.Enabled = false;
        buttonIssue_MDA.Click += IssueBook_Click;

        flowLayoutPanelReturn_MDA.Name = "flowLayoutPanelReturn_MDA";
        flowLayoutPanelReturn_MDA.Dock = DockStyle.Bottom;
        flowLayoutPanelReturn_MDA.AutoSize = true;
        flowLayoutPanelReturn_MDA.WrapContents = false;

        labelReturnDate_MDA.Name = "labelReturnDate_MDA";
        labelReturnDate_MDA.Text = "Дата возврата";
        labelReturnDate_MDA.Anchor = AnchorStyles.Left;
        labelReturnDate_MDA.AutoSize = true;

        dateTimePickerReturn_MDA.Name = "dateTimePickerReturn_MDA";
        dateTimePickerReturn_MDA.AccessibleName = "Дата возврата";
        dateTimePickerReturn_MDA.Format = DateTimePickerFormat.Short;
        dateTimePickerReturn_MDA.Width = 130;

        buttonReturn_MDA.Name = "buttonReturn_MDA";
        buttonReturn_MDA.Text = "Отметить возврат";
        buttonReturn_MDA.AutoSize = true;
        buttonReturn_MDA.Enabled = false;
        buttonReturn_MDA.Click += ReturnBook_Click;

        dataGridViewReaders_MDA.Name = "dataGridViewReaders_MDA";
        dataGridViewReaders_MDA.Dock = DockStyle.Fill;
        dataGridViewReaders_MDA.AccessibleName = "Зарегистрированные читатели";
        dataGridViewReaders_MDA.AutoGenerateColumns = false;
        dataGridViewReaders_MDA.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dataGridViewReaders_MDA.ReadOnly = true;
        dataGridViewReaders_MDA.AllowUserToAddRows = false;
        dataGridViewReaders_MDA.AllowUserToDeleteRows = false;
        dataGridViewReaders_MDA.RowHeadersVisible = false;
        dataGridViewReaders_MDA.MultiSelect = false;
        dataGridViewReaders_MDA.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

        dataGridViewLoans_MDA.Name = "dataGridViewLoans_MDA";
        dataGridViewLoans_MDA.Dock = DockStyle.Fill;
        dataGridViewLoans_MDA.AccessibleName = "Журнал выдач";
        dataGridViewLoans_MDA.AutoGenerateColumns = false;
        dataGridViewLoans_MDA.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dataGridViewLoans_MDA.ReadOnly = true;
        dataGridViewLoans_MDA.AllowUserToAddRows = false;
        dataGridViewLoans_MDA.AllowUserToDeleteRows = false;
        dataGridViewLoans_MDA.RowHeadersVisible = false;
        dataGridViewLoans_MDA.MultiSelect = false;
        dataGridViewLoans_MDA.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dataGridViewLoans_MDA.CurrentCellChanged += CurrentLoan_Changed;

        columnReaderCardNumber_MDA.Name = "columnReaderCardNumber_MDA";
        columnReaderCardNumber_MDA.HeaderText = "Номер билета";
        columnReaderCardNumber_MDA.DataPropertyName = "CardNumber";
        columnReaderCardNumber_MDA.FillWeight = 70F;
        columnReaderCardNumber_MDA.SortMode = DataGridViewColumnSortMode.NotSortable;

        columnReaderFullName_MDA.Name = "columnReaderFullName_MDA";
        columnReaderFullName_MDA.HeaderText = "ФИО";
        columnReaderFullName_MDA.DataPropertyName = "FullName";
        columnReaderFullName_MDA.FillWeight = 110F;
        columnReaderFullName_MDA.SortMode = DataGridViewColumnSortMode.NotSortable;

        columnReaderAddress_MDA.Name = "columnReaderAddress_MDA";
        columnReaderAddress_MDA.HeaderText = "Адрес";
        columnReaderAddress_MDA.DataPropertyName = "Address";
        columnReaderAddress_MDA.FillWeight = 120F;
        columnReaderAddress_MDA.SortMode = DataGridViewColumnSortMode.NotSortable;

        columnReaderPhone_MDA.Name = "columnReaderPhone_MDA";
        columnReaderPhone_MDA.HeaderText = "Телефон";
        columnReaderPhone_MDA.DataPropertyName = "Phone";
        columnReaderPhone_MDA.FillWeight = 80F;
        columnReaderPhone_MDA.SortMode = DataGridViewColumnSortMode.NotSortable;

        columnLoanBookTitle_MDA.Name = "columnLoanBookTitle_MDA";
        columnLoanBookTitle_MDA.HeaderText = "Книга";
        columnLoanBookTitle_MDA.DataPropertyName = "BookTitle";
        columnLoanBookTitle_MDA.FillWeight = 145F;
        columnLoanBookTitle_MDA.SortMode = DataGridViewColumnSortMode.NotSortable;

        columnLoanCardNumber_MDA.Name = "columnLoanCardNumber_MDA";
        columnLoanCardNumber_MDA.HeaderText = "Номер билета";
        columnLoanCardNumber_MDA.DataPropertyName = "CardNumber";
        columnLoanCardNumber_MDA.FillWeight = 80F;
        columnLoanCardNumber_MDA.SortMode = DataGridViewColumnSortMode.NotSortable;

        columnLoanIssuedOn_MDA.Name = "columnLoanIssuedOn_MDA";
        columnLoanIssuedOn_MDA.HeaderText = "Дата выдачи";
        columnLoanIssuedOn_MDA.DataPropertyName = "IssuedOn";
        columnLoanIssuedOn_MDA.FillWeight = 85F;
        columnLoanIssuedOn_MDA.SortMode = DataGridViewColumnSortMode.NotSortable;
        columnLoanIssuedOn_MDA.DefaultCellStyle.Format = "dd.MM.yyyy";

        columnLoanReturnedOn_MDA.Name = "columnLoanReturnedOn_MDA";
        columnLoanReturnedOn_MDA.HeaderText = "Дата возврата";
        columnLoanReturnedOn_MDA.DataPropertyName = "ReturnedOn";
        columnLoanReturnedOn_MDA.FillWeight = 90F;
        columnLoanReturnedOn_MDA.SortMode = DataGridViewColumnSortMode.NotSortable;
        columnLoanReturnedOn_MDA.DefaultCellStyle.Format = "dd.MM.yyyy";

        toolStripJournal_MDA.Items.AddRange(new ToolStripItem[] { toolStripButtonOpenJournal_MDA, toolStripButtonSaveJournal_MDA });
        tabControlJournal_MDA.TabPages.Add(tabPageReaders_MDA);
        tabControlJournal_MDA.TabPages.Add(tabPageLoans_MDA);

        tableLayoutPanelReader_MDA.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 18F));
        tableLayoutPanelReader_MDA.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 29F));
        tableLayoutPanelReader_MDA.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34F));
        tableLayoutPanelReader_MDA.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 19F));
        tableLayoutPanelReader_MDA.Controls.Add(labelCard_MDA, 0, 0);
        tableLayoutPanelReader_MDA.Controls.Add(textBoxCard_MDA, 0, 1);
        tableLayoutPanelReader_MDA.Controls.Add(labelName_MDA, 1, 0);
        tableLayoutPanelReader_MDA.Controls.Add(textBoxName_MDA, 1, 1);
        tableLayoutPanelReader_MDA.Controls.Add(labelAddress_MDA, 2, 0);
        tableLayoutPanelReader_MDA.Controls.Add(textBoxAddress_MDA, 2, 1);
        tableLayoutPanelReader_MDA.Controls.Add(labelPhone_MDA, 3, 0);
        tableLayoutPanelReader_MDA.Controls.Add(textBoxPhone_MDA, 3, 1);
        tableLayoutPanelReader_MDA.Controls.Add(buttonAddReader_MDA, 0, 2);
        tableLayoutPanelReader_MDA.SetColumnSpan(buttonAddReader_MDA, 4);

        tableLayoutPanelLoan_MDA.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));
        tableLayoutPanelLoan_MDA.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
        tableLayoutPanelLoan_MDA.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
        tableLayoutPanelLoan_MDA.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        tableLayoutPanelLoan_MDA.Controls.Add(labelBook_MDA, 0, 0);
        tableLayoutPanelLoan_MDA.Controls.Add(labelLoanReader_MDA, 1, 0);
        tableLayoutPanelLoan_MDA.Controls.Add(labelIssueDate_MDA, 2, 0);
        tableLayoutPanelLoan_MDA.Controls.Add(comboBoxBook_MDA, 0, 1);
        tableLayoutPanelLoan_MDA.Controls.Add(comboBoxReader_MDA, 1, 1);
        tableLayoutPanelLoan_MDA.Controls.Add(dateTimePickerIssue_MDA, 2, 1);
        tableLayoutPanelLoan_MDA.Controls.Add(buttonIssue_MDA, 3, 1);
        flowLayoutPanelReturn_MDA.Controls.Add(labelReturnDate_MDA);
        flowLayoutPanelReturn_MDA.Controls.Add(dateTimePickerReturn_MDA);
        flowLayoutPanelReturn_MDA.Controls.Add(buttonReturn_MDA);

        dataGridViewReaders_MDA.Columns.AddRange(new DataGridViewColumn[] { columnReaderCardNumber_MDA, columnReaderFullName_MDA, columnReaderAddress_MDA, columnReaderPhone_MDA });
        dataGridViewLoans_MDA.Columns.AddRange(new DataGridViewColumn[] { columnLoanBookTitle_MDA, columnLoanCardNumber_MDA, columnLoanIssuedOn_MDA, columnLoanReturnedOn_MDA });
        tabPageReaders_MDA.Controls.Add(dataGridViewReaders_MDA);
        tabPageReaders_MDA.Controls.Add(tableLayoutPanelReader_MDA);
        tabPageLoans_MDA.Controls.Add(dataGridViewLoans_MDA);
        tabPageLoans_MDA.Controls.Add(flowLayoutPanelReturn_MDA);
        tabPageLoans_MDA.Controls.Add(tableLayoutPanelLoan_MDA);

        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(800, 440);
        MinimumSize = new Size(650, 380);
        Name = "FormCirculation_MDA";
        Text = "Читатели и выдачи";
        StartPosition = FormStartPosition.CenterParent;
        ShowInTaskbar = false;
        Controls.Add(tabControlJournal_MDA);
        Controls.Add(toolStripJournal_MDA);
        ((System.ComponentModel.ISupportInitialize)dataGridViewLoans_MDA).EndInit();
        ((System.ComponentModel.ISupportInitialize)dataGridViewReaders_MDA).EndInit();
        flowLayoutPanelReturn_MDA.ResumeLayout(false);
        flowLayoutPanelReturn_MDA.PerformLayout();
        tableLayoutPanelLoan_MDA.ResumeLayout(false);
        tableLayoutPanelLoan_MDA.PerformLayout();
        tableLayoutPanelReader_MDA.ResumeLayout(false);
        tableLayoutPanelReader_MDA.PerformLayout();
        tabPageLoans_MDA.ResumeLayout(false);
        tabPageLoans_MDA.PerformLayout();
        tabPageReaders_MDA.ResumeLayout(false);
        tabPageReaders_MDA.PerformLayout();
        tabControlJournal_MDA.ResumeLayout(false);
        tabControlJournal_MDA.PerformLayout();
        toolStripJournal_MDA.ResumeLayout(false);
        toolStripJournal_MDA.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }
}
