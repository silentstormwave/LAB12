using System.ComponentModel;

namespace LAB12;

public partial class Form1 : Form
{
    private readonly BindingList<Contact> contacts = new();
    private readonly BindingSource bindingSource = new();

    public Form1()
    {
        InitializeComponent();

        contacts.Add(new Contact { Name = "Анна", City = "Минск", Phone = "+375 (29) 111-22-33" });
        contacts.Add(new Contact { Name = "Иван", City = "Гродно", Phone = "+375 (29) 444-55-66" });
        contacts.Add(new Contact { Name = "Мария", City = "Брест", Phone = "+375 (33) 777-88-99" });

        bindingSource.DataSource = contacts;
        dataGridViewContacts.DataSource = bindingSource;

        UpdateStatus("Готово");
    }

    private void UpdateStatus(string message)
    {
        labelStatus.Text = $"{message} (всего контактов: {contacts.Count})";
    }

    private Contact? GetSelectedContact()
    {
        if (dataGridViewContacts.CurrentRow == null)
        {
            return null;
        }
        return dataGridViewContacts.CurrentRow.DataBoundItem as Contact;
    }

    private void buttonAdd_Click(object? sender, EventArgs e)
    {
        using AddContactForm addForm = new AddContactForm();
        if (addForm.ShowDialog() == DialogResult.OK && addForm.NewContact != null)
        {
            contacts.Add(addForm.NewContact);
            UpdateStatus($"Добавлен контакт: {addForm.NewContact.Name}");
            MessageBox.Show(
                "Контакт успешно добавлен.",
                "Информация",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }
    }

    private void buttonDetails_Click(object? sender, EventArgs e)
    {
        Contact? selected = GetSelectedContact();
        if (selected == null)
        {
            MessageBox.Show(
                "Выберите контакт из списка для просмотра подробной информации.",
                "Подсказка",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
            return;
        }

        ContactDetailsForm detailsForm = new ContactDetailsForm(selected);
        detailsForm.Show();
        UpdateStatus($"Открыты подробности: {selected.Name}");
    }

    private void buttonDelete_Click(object? sender, EventArgs e)
    {
        Contact? selected = GetSelectedContact();
        if (selected == null)
        {
            MessageBox.Show(
                "Выберите контакт из списка для удаления.",
                "Подсказка",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
            return;
        }

        DialogResult result = MessageBox.Show(
            $"Вы действительно хотите удалить контакт «{selected.Name}»?",
            "Подтверждение удаления",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question
        );

        if (result == DialogResult.Yes)
        {
            string deletedName = selected.Name;
            contacts.Remove(selected);
            UpdateStatus($"Удалён контакт: {deletedName}");
            MessageBox.Show(
                "Контакт успешно удалён.",
                "Удаление выполнено",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }
    }
}
