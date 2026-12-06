using System;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;

public class LinkChecker
{
    private readonly HttpClient client = new HttpClient();

    public string[] Urls =
    {
        "https://claude.ai/",
        "https://translate.google.com/",
        "https://lichess.org/training/",
        "https://www.nerac.com/glossary/heuristic/",
        "https://keep.google.com/",
        "https://lostpedia.fandom.com/wiki/Heuristics",
        "https://en.wikipedia.org/wiki/Availability_heuristic",
        "https://www.lyft.com/404",
        "https://httpbin.org/#/HTTP%20Methods",
        "https://web.telegram.org/",
        "https://docs.google.com/",
        "https://docs.unity.com/",
    };

    private readonly List<Task<LinkReport>> buzzers = new List<Task<LinkReport>>();

    private readonly SemaphoreSlim semaphore = new SemaphoreSlim(3, 3);

    public async Task Run()
    {
        using var tokenSource = new CancellationTokenSource();
        var ct = tokenSource.Token;
        client.Timeout = TimeSpan.FromSeconds(5);
        ConsoleCancelEventHandler handler = (sender, args) =>
        {
            args.Cancel = true;
            Console.WriteLine("\n[Ctrl+C detected] STOPPING REQUESTS...");
            tokenSource.Cancel();
        };
        Console.CancelKeyPress += handler;

        var start = Stopwatch.GetTimestamp();

        for (int i = 0; i < Urls.Length; i++)
        {
            buzzers.Add(Access(Urls[i], ct));
        }

        LinkReport[] AllOutcomes = await Task.WhenAll(buzzers);
        tokenSource.Cancel();
        TimeSpan finish = Stopwatch.GetElapsedTime(start);
        var grouped = AllOutcomes.GroupBy(x => x.Outcome);
        foreach (var g in grouped)
        {
            Console.WriteLine($"{g.Key}: ");
            foreach (var e in g)
            {
                Console.WriteLine($"Address: {e.DirName}");
            }
        }
        Console.WriteLine($"Time spent overall: {finish}");
        Console.CancelKeyPress -= handler;
    }

    public LinkChecker()
    {
        client.DefaultRequestHeaders.UserAgent.ParseAdd("MyLinkChecker");
    }

    public record LinkReport(string DirName, string Outcome);

    public async Task<LinkReport> Access(string url, CancellationToken ct)
    {
        try
        {
            await semaphore.WaitAsync(ct);
        }
        catch (OperationCanceledException e)
        {
            if (ct.IsCancellationRequested)
            {
                Console.WriteLine($"Opp is cancelled {e.Message}");
                return new LinkReport(url, "Cancelled");
            }
        }
        if (ct.IsCancellationRequested)
        {
            return new LinkReport(url, "Cancelled");
        }
        try
        {
            string output = "";
            using var content = await client.GetAsync(url, ct);
            content.EnsureSuccessStatusCode();
            output = $"Response of {url}: {content}";
            output = output.Length >= 100 ? output.Substring(0, 100) : output;
            await Task.Delay(2000, ct);

            if (ct.IsCancellationRequested)
            {
                Console.WriteLine($"Task is canceled: {url}");
                ct.ThrowIfCancellationRequested();
                return new LinkReport(url, "Cancelled");
            }
            Console.WriteLine(output);
            return new LinkReport(url, "Success");
        }
        catch (HttpRequestException e)
        {
            Console.WriteLine($"Connection error {e.Message}");
            return new LinkReport(url, "Error");
        }
        catch (OperationCanceledException e)
        {
            if (ct.IsCancellationRequested)
            {
                Console.WriteLine($"Operation is canceled: {e.Message}");
                return new LinkReport(url, "Cancelled");
            }
            else
            {
                return new LinkReport(url, "Timeout");
            }
        }
        finally
        {
            semaphore.Release();
        }
    }
}
