namespace LAB12;

public partial class ContactDetailsForm : Form
{
    public ContactDetailsForm(Contact contact)
    {
        InitializeComponent();
        labelName.Text = "Имя: " + contact.Name;
        labelCity.Text = "Город: " + contact.City;
        labelPhone.Text = "Телефон: " + contact.Phone;
    }

    private void buttonClose_Click(object? sender, EventArgs e)
    {
        Close();
    }
}
