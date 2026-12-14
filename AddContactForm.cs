namespace LAB12;

public partial class AddContactForm : Form
{
    public Contact? NewContact { get; private set; }

    public AddContactForm()
    {
        InitializeComponent();
    }

    private void buttonAdd_Click(object? sender, EventArgs e)
    {
        string name = textBoxName.Text.Trim();
        if (string.IsNullOrEmpty(name))
        {
            MessageBox.Show(
                "Введите имя контакта.",
                "Предупреждение",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
            );
            textBoxName.Focus();
            return;
        }

        NewContact = new Contact
        {
            Name = name,
            City = textBoxCity.Text.Trim(),
            Phone = textBoxPhone.Text.Trim()
        };

        DialogResult = DialogResult.OK;
        Close();
    }

    private void buttonCancel_Click(object? sender, EventArgs e)
    {
        DialogResult = DialogResult.Cancel;
        Close();
    }
}
