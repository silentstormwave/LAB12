namespace LAB12;

partial class ContactDetailsForm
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
        buttonClose = new Button();
        SuspendLayout();

        labelName.AutoSize = true;
        labelName.Location = new Point(25, 25);
        labelName.Name = "labelName";
        labelName.Size = new Size(100, 15);
        labelName.TabIndex = 0;
        labelName.Text = "Имя:";

        labelCity.AutoSize = true;
        labelCity.Location = new Point(25, 60);
        labelCity.Name = "labelCity";
        labelCity.Size = new Size(100, 15);
        labelCity.TabIndex = 1;
        labelCity.Text = "Город:";

        labelPhone.AutoSize = true;
        labelPhone.Location = new Point(25, 95);
        labelPhone.Name = "labelPhone";
        labelPhone.Size = new Size(100, 15);
        labelPhone.TabIndex = 2;
        labelPhone.Text = "Телефон:";

        buttonClose.Location = new Point(110, 135);
        buttonClose.Name = "buttonClose";
        buttonClose.Size = new Size(95, 30);
        buttonClose.TabIndex = 3;
        buttonClose.Text = "Закрыть";
        buttonClose.UseVisualStyleBackColor = true;
        buttonClose.Click += buttonClose_Click;

        ClientSize = new Size(320, 185);
        Controls.Add(labelName);
        Controls.Add(labelCity);
        Controls.Add(labelPhone);
        Controls.Add(buttonClose);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "ContactDetailsForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Информация о контакте";
        ResumeLayout(false);
        PerformLayout();
    }

    private Label labelName = null!;
    private Label labelCity = null!;
    private Label labelPhone = null!;
    private Button buttonClose = null!;
}
