namespace GradeApp;

public class Student
{
    int Id;
    string Name;
    int Marks;

    public Student(int id, string name, int marks)
    {
        Id = id;
        Name = name;
        Marks = marks;
    }

    public void Show()
    {
        Console.WriteLine("Id: " + Id);
        Console.WriteLine("Name: " + Name);
        Console.WriteLine("Marks: " + Marks);
        Console.WriteLine();
    }

    public int Average()
    {
        return Marks;
    }
}