public class Experiment
{
    public static async Task Exp()
    {
        using var source = new CancellationTokenSource(TimeSpan.FromSeconds(2));
        CancellationToken token = source.Token;

        static async Task<string> PingServerAsync(string ServerName, CancellationToken token)
        {
            var random = Random.Shared.Next(500, 3001);
            var task = Task.Delay(random, token); //Why not Thread.Sleep? What is the difference?
            await task;
            return $"{ServerName} responded in {random}";
        }
        string[] servers =
        {
            "AuthService",
            "PayentService",
            "OrderService",
            "InverntoryService",
            "EmailService",
        };
        var tasks = servers.Select(s => PingServerAsync(s, token)).ToList();
        try
        {
            await foreach (Task<string> t in Task.WhenEach(tasks))
            {
                Console.WriteLine(await t);
            }
        }
        catch (OperationCanceledException)
        {
            Console.WriteLine("Too slow");
        }
    }
}
