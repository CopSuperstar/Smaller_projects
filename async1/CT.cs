public class Example
{
    public static async Task Run()
    {
        using var source = new CancellationTokenSource();
        CancellationToken token = source.Token;

        // 1. Create 11 tasks using Task.Run instead of TaskFactory
        var tasks = Enumerable
            .Range(1, 11)
            .Select(iteration =>
                Task.Run(
                    () =>
                    {
                        int[] values = new int[10];
                        for (int i = 0; i < 10; i++)
                        {
                            // Stop immediately if another task already canceled
                            token.ThrowIfCancellationRequested();

                            // Thread-safe random in modern .NET (no lock needed!)
                            int value = Random.Shared.Next(0, 101);

                            if (value == 0)
                            {
                                Console.WriteLine($"Cancelling at task {iteration}");
                                source.Cancel();
                                token.ThrowIfCancellationRequested();
                            }
                            values[i] = value;
                        }
                        return values;
                    },
                    token
                )
            )
            .ToList();

        try
        {
            // 2. Await all tasks instead of ContinueWhenAll + .Result
            int[][] results = await Task.WhenAll(tasks);

            Console.WriteLine("Calculating overall mean...");
            double mean = results.SelectMany(r => r).Average();
            Console.WriteLine($"The mean is {mean}.");
        }
        catch (OperationCanceledException)
        {
            // 3. 'await' automatically unwraps AggregateException into OperationCanceledException
            Console.WriteLine("Unable to compute mean: A task was canceled.");
        }
    }
}
