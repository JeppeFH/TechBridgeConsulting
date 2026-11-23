namespace Domain.ValueObjects.Employee;

public record EmployeeName
{
    public string FirstName { get; private set; }
    public string LastName { get; private set; }

    public string FullName => $"{FirstName} {LastName}";

    // For EF Core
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
