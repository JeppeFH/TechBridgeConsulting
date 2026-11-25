namespace Domain.ValueObjects.Employee;

public record EmployeeName
{
    public string FirstName { get; private set; } = string.Empty;
    public string LastName { get; private set; } = string.Empty;

    public string FullName => $"{FirstName} {LastName}";

    private EmployeeName() { }

    public EmployeeName(string firstName, string lastName)
    {
        if (string.IsNullOrWhiteSpace(firstName))
        {
            throw new ArgumentException("Fornavn må ikke være tomt.", nameof(firstName));
        }

        if (string.IsNullOrWhiteSpace(lastName))
        {
            throw new ArgumentException("Efternavn må ikke være tomt.", nameof(lastName));
        }

        FirstName = firstName.Trim();
        LastName = lastName.Trim();
    }
}
