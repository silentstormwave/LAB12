using System.ComponentModel;

namespace LAB12;

public class Contact
{
    [DisplayName("Имя")]
    public string Name { get; set; } = string.Empty;

    [DisplayName("Город")]
    public string City { get; set; } = string.Empty;

    [DisplayName("Телефон")]
    public string Phone { get; set; } = string.Empty;
}
