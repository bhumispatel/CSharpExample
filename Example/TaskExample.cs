using System;
using System.Threading.Tasks;
public class TaskExample
{
    public static async Task Main()
    {
        Console.WriteLine("Main method started");
        // Start a task without awaiting it. This simulates fire-and-forget behavior and everything is background.
        _ = Task.Run(async () =>
        {
            Console.WriteLine("Task started");
            await Task.Delay(1000);
            Console.WriteLine("Task Completed");
        });

        // Use the Task Parallel Library (TPL) — specifically Parallel.ForEach, Task.Run, or async/await depending on workload.
        // Parallel.ForEachAsync automatically handles:
        // Thread pooling
        // Load balancing
        // Scheduling
        // Async operations

        // ✔ CPU-bound → Parallel.ForEach / Parallel.ForEachAsync
        // ✔ I/O-bound → async + Task.WhenAll

        // Parallel CPU + I/O operations
        var items = new[] { 1, 2, 3, 4, 5 };
        Parallel.ForEachAsync(items, new ParallelOptions { MaxDegreeOfParallelism = 2 }, async (item, cancellationToken) =>
        {
            Console.WriteLine($"Processing item {item}");
            await Task.Delay(500); // Simulate async work
            Console.WriteLine($"Completed item {item}");
        }).Wait(); // Wait for all tasks to complete before exiting Main

        // *******************Parallel I/O-bound operations - better**************************
        // option using Task.WhenAll
        // 🎯 When to use Task.WhenAll
        // ✔ Parallel HTTP/API calls
        // ✔ Parallel DB calls
        // ✔ Multiple files reading
        // ✔ multiple downloads/uploads
        // ✔ Sending multiple emails at the same time
        // ✔ Async work inside loops
        // Task.WhenAll allows multiple tasks to run concurrently and 
        // returns a single task that completes when all of them 
        // are finished. It improves performance because tasks run 
        // in parallel, not sequentially. It also aggregates results 
        //  and exceptions.
        var tasks = Enumerable.Range(1, 5)
        .Select(async i =>
        {
            Console.WriteLine($"Downloading {i} on thread {Thread.CurrentThread.ManagedThreadId}");
            await Task.Delay(500); // Simulate API/DB call
        });

        await Task.WhenAll(tasks);
    }
}