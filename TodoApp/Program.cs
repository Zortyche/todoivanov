using TodoApp;

var tasks = new TodoList();
Console.WriteLine("add <task>, remove <index>, list, clear, done <index>, search <text>, exit");
while (true)
{
    Console.Write("> ");
    string? line = Console.ReadLine();
    if (line == null) break;
    string[] parts = line.Trim().Split(' ', 2);
    string text = parts.Length > 1 ? parts[1].Trim() : "";
    switch (parts[0].ToLower())
    {
        case "add":
            tasks.Add(text);
            break;
        case "remove":
            if (!int.TryParse(text, out int index) || !tasks.Remove(index))
                Console.WriteLine("Invalid index");
            break;
        case "done":
            if (!int.TryParse(text, out int number) || !tasks.Done(number))
                Console.WriteLine("Invalid index");
            break;
        case "list":
            var all = tasks.GetAll();
            for (int i = 0; i < all.Count; i++)
                Console.WriteLine($"{i}: {all[i]}");
            break;
        case "clear":
            tasks.Clear();
            break;
        case "search":
            foreach (string task in tasks.Search(text))
                Console.WriteLine(task);
            break;
        case "exit":
            return;
        default:
            Console.WriteLine("Unknown command");
            break;
    }
}
