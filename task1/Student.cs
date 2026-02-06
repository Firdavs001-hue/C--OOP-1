namespace task1;

public class Student
{
    public string Name{get;set;} = string.Empty;
    public int Age{get;set;}
    public double Grade{get;set;}

    public Student(string name, int age, double grade)
    {
        Name = name;
        Age = age;
        Grade = grade;
    }
}
