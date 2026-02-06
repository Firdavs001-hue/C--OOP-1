namespace task3;

public class Task
{
    public string Title{get;set;} = string.Empty;
    public string Description{get;set;} = string.Empty;
    public bool IsCompleted{get;set;}
    public string DateTime{get;set;} = string.Empty;

    Task(){}
    Task(string title, string description, bool isCompleted, string date)
    {
        Title = title;
        Description = description;
        IsCompleted  = isCompleted;
        DateTime = date;
    }
}
