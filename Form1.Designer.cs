namespace LAB12;

partial class Form1
{
    private System.ComponentModel.IContainer components = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        dataGridViewContacts = new DataGridView();
        buttonAdd = new Button();
        buttonDetails = new Button();
        buttonDelete = new Button();
        labelStatus = new Label();
        ((System.ComponentModel.ISupportInitialize)dataGridViewContacts).BeginInit();
        SuspendLayout();

        dataGridViewContacts.AllowUserToAddRows = false;
        dataGridViewContacts.AllowUserToDeleteRows = false;
        dataGridViewContacts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dataGridViewContacts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dataGridViewContacts.Location = new Point(20, 20);
        dataGridViewContacts.MultiSelect = false;
        dataGridViewContacts.Name = "dataGridViewContacts";
        dataGridViewContacts.ReadOnly = true;
        dataGridViewContacts.RowHeadersVisible = false;
        dataGridViewContacts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dataGridViewContacts.Size = new Size(540, 240);
        dataGridViewContacts.TabIndex = 0;

        buttonAdd.Location = new Point(20, 278);
        buttonAdd.Name = "buttonAdd";
        buttonAdd.Size = new Size(110, 32);
        buttonAdd.TabIndex = 1;
        buttonAdd.Text = "Добавить";
        buttonAdd.UseVisualStyleBackColor = true;
        buttonAdd.Click += buttonAdd_Click;

        buttonDetails.Location = new Point(145, 278);
        buttonDetails.Name = "buttonDetails";
        buttonDetails.Size = new Size(110, 32);
        buttonDetails.TabIndex = 2;
        buttonDetails.Text = "Подробности";
        buttonDetails.UseVisualStyleBackColor = true;
        buttonDetails.Click += buttonDetails_Click;

        buttonDelete.Location = new Point(270, 278);
        buttonDelete.Name = "buttonDelete";
        buttonDelete.Size = new Size(110, 32);
        buttonDelete.TabIndex = 3;
        buttonDelete.Text = "Удалить";
        buttonDelete.UseVisualStyleBackColor = true;
        buttonDelete.Click += buttonDelete_Click;

        labelStatus.AutoSize = true;
        labelStatus.Location = new Point(20, 326);
        labelStatus.Name = "labelStatus";
        labelStatus.Size = new Size(45, 15);
        labelStatus.TabIndex = 4;
        labelStatus.Text = "Готово";

        ClientSize = new Size(580, 360);
        Controls.Add(dataGridViewContacts);
        Controls.Add(buttonAdd);
        Controls.Add(buttonDetails);
        Controls.Add(buttonDelete);
        Controls.Add(labelStatus);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Name = "Form1";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Мои контакты";
        ((System.ComponentModel.ISupportInitialize)dataGridViewContacts).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    private DataGridView dataGridViewContacts = null!;
    private Button buttonAdd = null!;
    private Button buttonDetails = null!;
    private Button buttonDelete = null!;
    private Label labelStatus = null!;
}
