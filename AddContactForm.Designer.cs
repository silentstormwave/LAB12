namespace LAB12;

partial class AddContactForm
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
        labelName = new Label();
        labelCity = new Label();
        labelPhone = new Label();
        textBoxName = new TextBox();
        textBoxCity = new TextBox();
        textBoxPhone = new TextBox();
        buttonAdd = new Button();
        buttonCancel = new Button();
        SuspendLayout();

        labelName.AutoSize = true;
        labelName.Location = new Point(20, 23);
        labelName.Name = "labelName";
        labelName.Size = new Size(34, 15);
        labelName.TabIndex = 0;
        labelName.Text = "Имя:";

        textBoxName.Location = new Point(95, 20);
        textBoxName.Name = "textBoxName";
        textBoxName.Size = new Size(210, 23);
        textBoxName.TabIndex = 1;

        labelCity.AutoSize = true;
        labelCity.Location = new Point(20, 63);
        labelCity.Name = "labelCity";
        labelCity.Size = new Size(44, 15);
        labelCity.TabIndex = 2;
        labelCity.Text = "Город:";

        textBoxCity.Location = new Point(95, 60);
        textBoxCity.Name = "textBoxCity";
        textBoxCity.Size = new Size(210, 23);
        textBoxCity.TabIndex = 3;

        labelPhone.AutoSize = true;
        labelPhone.Location = new Point(20, 103);
        labelPhone.Name = "labelPhone";
        labelPhone.Size = new Size(58, 15);
        labelPhone.TabIndex = 4;
        labelPhone.Text = "Телефон:";

        textBoxPhone.Location = new Point(95, 100);
        textBoxPhone.Name = "textBoxPhone";
        textBoxPhone.Size = new Size(210, 23);
        textBoxPhone.TabIndex = 5;

        buttonAdd.Location = new Point(95, 145);
        buttonAdd.Name = "buttonAdd";
        buttonAdd.Size = new Size(95, 30);
        buttonAdd.TabIndex = 6;
        buttonAdd.Text = "Добавить";
        buttonAdd.UseVisualStyleBackColor = true;
        buttonAdd.Click += buttonAdd_Click;

        buttonCancel.Location = new Point(210, 145);
        buttonCancel.Name = "buttonCancel";
        buttonCancel.Size = new Size(95, 30);
        buttonCancel.TabIndex = 7;
        buttonCancel.Text = "Отмена";
        buttonCancel.UseVisualStyleBackColor = true;
        buttonCancel.Click += buttonCancel_Click;

        AcceptButton = buttonAdd;
        CancelButton = buttonCancel;
        ClientSize = new Size(330, 195);
        Controls.Add(labelName);
        Controls.Add(textBoxName);
        Controls.Add(labelCity);
        Controls.Add(textBoxCity);
        Controls.Add(labelPhone);
        Controls.Add(textBoxPhone);
        Controls.Add(buttonAdd);
        Controls.Add(buttonCancel);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "AddContactForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Добавить контакт";
        ResumeLayout(false);
        PerformLayout();
    }

    private Label labelName = null!;
    private Label labelCity = null!;
    private Label labelPhone = null!;
    private TextBox textBoxName = null!;
    private TextBox textBoxCity = null!;
    private TextBox textBoxPhone = null!;
    private Button buttonAdd = null!;
    private Button buttonCancel = null!;
}
