using ApiPractice;

bool useSolution = args.Contains("--solution");
var words = args.Where(a => !a.StartsWith("--")).ToArray();

if (words.FirstOrDefault() == "test")
    return await ApiPractice.Tests.ApiTests.RunAsync(words.ElementAtOrDefault(1), useSolution);

var app = AppFactory.Create(useSolution);
app.Urls.Add("http://localhost:5080");
Console.WriteLine($"Running {(useSolution ? "SOLUTION" : "your")} controllers on http://localhost:5080  (Ctrl+C to stop)");
await app.RunAsync();
return 0;
