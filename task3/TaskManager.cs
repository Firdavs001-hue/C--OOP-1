namespace task3;

public class TaskManager
{
    public string UserName{get;set;} = string.Empty;
    List<Task> tasks = new List<Task>();

    public TaskManager(){}
    public TaskManager(string userName)
    {
        UserName = userName;
    }

    public void AddTask(Task task)
    {
        tasks.Add(task);
    }

    public void RemoveTask(Task task)
    {
        var existing = tasks.Find(t=>t.Title == task.Title);
        if(existing != null)
        {
            tasks.Remove(task);
            Console.WriteLine("The task is deleted.");
        }
        else
        {
            Console.WriteLine("We do not have like this task.");
        }
    }

    public Task FindTask(string title)
    {
        var existing = tasks.Find(t=>t.Title==title);
        if(existing != null)
        {
            return existing;
        }
        else
        {
            return null;
        }
    }

    public void AllTasks()
    {
        Console.WriteLine("All the tasks: ");
        foreach (var item in tasks)
        {
            Console.WriteLine($"Title: {item.Title}, Is completed: {item.IsCompleted}, Date: {item.DateTime}");
        }
    }
}
