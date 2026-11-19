namespace Domain.ValueObjects.Employee;

public record ContactInfo
{
    public string Email { get; private set; }
    public string PhoneNumber { get; private set; }

    // For EF Core
    private ContactInfo() { }

    public ContactInfo(string email, string phoneNumber)
    {
        bool isValidEmail = !string.IsNullOrWhiteSpace(email);
        bool isValidPhoneNumber = !string.IsNullOrWhiteSpace(phoneNumber);

        if (!isValidEmail && !isValidPhoneNumber)
        {
            throw new ArgumentException("Der skal angives mindst én kontaktoplysning (mail eller telefon).");
        }

        if (isValidEmail && !email!.Contains("@"))
        {
            throw new ArgumentException("Ugyldig email-adresse.", nameof(email));
        }

        if (isValidPhoneNumber && !phoneNumber!.Replace(" ", string.Empty).All(char.IsDigit))
        {
            throw new ArgumentException("Telefonnummeret må kun indeholde tal", nameof(phoneNumber));
        }

        Email = isValidEmail ? email!.Trim() : string.Empty;
        PhoneNumber = isValidPhoneNumber ? phoneNumber!.Trim() : string.Empty;
    }
}
