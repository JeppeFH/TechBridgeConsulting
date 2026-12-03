namespace Domain.ValueObjects.Shared;

public record VOContactInfo
{
    public string Email { get; private set; } = string.Empty;
    public string PhoneNumber { get; private set; } = string.Empty;

    private VOContactInfo() { }

    public VOContactInfo(string? email, string? phoneNumber)
    {
        bool hasEmail = !string.IsNullOrWhiteSpace(email);
        bool hasPhoneNumber = !string.IsNullOrWhiteSpace(phoneNumber);

        if (!hasEmail && !hasPhoneNumber)
        {
            throw new ArgumentException("Der skal angives mindst én kontaktoplysning (mail eller telefon).");
        }

        if (hasEmail && !email!.Contains('@'))
        {
            throw new ArgumentException("Ugyldig email-adresse.", nameof(email));
        }

        if (hasPhoneNumber && !phoneNumber!.Replace(" ", string.Empty).All(char.IsDigit))
        {
            throw new ArgumentException("Telefonnummeret må kun indeholde tal.", nameof(phoneNumber));
        }

        Email = hasEmail ? email!.Trim() : string.Empty;
        PhoneNumber = hasPhoneNumber ? phoneNumber!.Replace(" ", string.Empty) : string.Empty;
    }
}
