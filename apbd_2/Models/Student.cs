namespace apbd_2.Models;

public class Student : User
{
    public string IndexNumber { get; }
    public override UserType Type => UserType.Student;

    public Student(string firstName, string lastName, string indexNumber)
        : base(firstName, lastName)
    {
        IndexNumber = indexNumber;
    }
}
