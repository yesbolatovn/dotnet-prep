using System.Text.Json;

namespace Dsa;

// Tiny test runner, so no NuGet packages are needed. You do not have to edit this.
public static class T
{
    private record Problem(string Topic, string Id, Action<bool> Run);
    private static readonly List<Problem> Problems = new();

    public static void Add<TImpl>(string topic, string id, TImpl mine, TImpl solution, Action<TImpl> test) =>
        Problems.Add(new(topic, id, useSolution => test(useSolution ? solution : mine)));

    public static void Eq<TValue>(TValue actual, TValue expected, string label = "")
    {
        var options = new JsonSerializerOptions { IncludeFields = true };
        string a = JsonSerializer.Serialize(actual, options), e = JsonSerializer.Serialize(expected, options);
        if (a != e) throw new Exception($"{label} expected {e} but got {a}".Trim());
    }

    public static int Run(string[] args)
    {
        bool useSolution = args.Contains("--solution");
        var filter = args.FirstOrDefault(a => !a.StartsWith("--"));

        if (filter == "list")
        {
            foreach (var p in Problems) Console.WriteLine($"{p.Topic,-12} {p.Id}");
            return 0;
        }

        var selected = Problems.Where(p => filter is null or "all" || p.Topic == filter || p.Id == filter).ToList();
        if (selected.Count == 0) { Console.WriteLine($"Nothing matches '{filter}'. Try: dotnet run -- list"); return 1; }

        int passed = 0, todo = 0, failed = 0;
        foreach (var p in selected)
        {
            var task = Task.Run(() => p.Run(useSolution));
            string? error = null;
            try { if (!task.Wait(TimeSpan.FromSeconds(3))) error = "TIMEOUT (infinite loop or too slow)"; }
            catch (AggregateException ex)
            {
                if (ex.InnerException is NotImplementedException) { todo++; Console.WriteLine($"  TODO  {p.Id}"); continue; }
                error = $"{ex.InnerException!.GetType().Name}: {ex.InnerException.Message}";
            }
            if (error is null) { passed++; Console.WriteLine($"  PASS  {p.Id}"); }
            else { failed++; Console.WriteLine($"  FAIL  {p.Id}  ->  {error}"); }
        }
        Console.WriteLine($"\nPassed {passed}, failed {failed}, not started {todo} (of {selected.Count})");
        return failed == 0 ? 0 : 1;
    }
}
