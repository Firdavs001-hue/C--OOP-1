namespace task1;

public class StudentManager
{
    public string Manager{get;set;} = string.Empty;
    private List<Student> students = new List<Student>();
    public StudentManager(){}
    public StudentManager(string name)
    {
        Manager = name;
    }
    public void AddStudent(Student student)
    {
        students.Add(student);
    }
    public void RemoveStudent(Student student)
    {
        var existing = students.Find(s=>s.Name==student.Name && s.Age==student.Age);
        if (existing != null)
        {
            students.Remove(existing);
        }
    }

    public void FindStudent(string name)
    {
        var existing = students.FindAll(s=>s.Name == name).ToList();
        if(existing != null)
        {
            Console.WriteLine($"{this.Manager} students.");
            foreach (var student in existing)
            {
                Console.WriteLine($"Name: {student.Name}, Age: {student.Age}, Grade: {student.Grade}");
            }
        }
    }
}
