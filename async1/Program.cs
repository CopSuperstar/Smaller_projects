// var sw = Stopwatch.StartNew();
// Task<int> a = Square(3, 2000);
// Task<int> b = Square(4, 1000);
// Task<int> c = Square(5, 500);
//
// var tasks = new List<Task<int>> { a, b, c };
//
// await foreach (var completed in Task.WhenEach(tasks))
// {
//     Console.WriteLine(await completed);
// }
//
// static async Task<int> Square(int n, int ms)
// {
//     await Task.Delay(ms);
//     return n * n;
// }

public class Program
{
    static async Task Main()
    {
        await Experiment.Exp();
        // var example = new Example();
        // example.Run();
    }
}
