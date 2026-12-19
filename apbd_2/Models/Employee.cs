namespace apbd_2.Models;

public class Employee : User
{
    public string Department { get; }
    public override UserType Type => UserType.Employee;

    public Employee(string firstName, string lastName, string department)
        : base(firstName, lastName)
    {
        Department = department;
    }
}
