namespace TodoApp;

public class TodoList
{
    private readonly List<string> tasks = new();

    public void Add(string text)
    {
        if (!string.IsNullOrWhiteSpace(text))
            tasks.Add(text.Trim());
    }

    public bool Remove(int index)
    {
        if (index < 0 || index >= tasks.Count) return false;
        tasks.RemoveAt(index);
        return true;
    }

    public List<string> GetAll() => new(tasks);
    public int Size() => tasks.Count;
    public void Clear() => tasks.Clear();

    public bool Done(int index)
    {
        if (index < 0 || index >= tasks.Count) return false;
        if (!tasks[index].StartsWith("[x] "))
            tasks[index] = "[x] " + tasks[index];
        return true;
    }

    public List<string> Search(string text)
    {
        return tasks.FindAll(task => task.Contains(text, StringComparison.OrdinalIgnoreCase));
    }
}
