namespace Domain;

/* Ydelse som medarbejder kan udføre, anvendes i EmployeeEntity */
public class EmployeeCompetency
{
    public Guid EmployeeId { get; private set; }
    public Guid ServiceId { get; private set; }

    private EmployeeCompetency() { }

    internal EmployeeCompetency(Guid employeeId, Guid serviceId)
    {
        EmployeeId = employeeId;
        ServiceId = serviceId;
    }
}
