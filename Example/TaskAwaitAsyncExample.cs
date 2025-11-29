
// | Scenario                                | Use                           |
// | --------------------------------------- | ----------------------------- |
// | Raw threads needed                      | **Thread**                    |
// | CPU-bound parallel work                 | **Task / TPL**                |
// | I/O-bound (DB, HTTP, file, cloud calls) | **Async/Await**               |
// | Scalability (e.g., ASP.NET Core)        | **Async/Await**               |
// | Background recurring jobs               | **Task**, `BackgroundService` |

// If you call an async method and DO NOT await it…
// ✔ The async operation starts
// ❌ But you do NOT wait for it to finish
// ❌ Errors inside it can be ignored or lost
// ✔ Execution continues immediately
// ❌ The method might end before the async work completes
// ❌ In ASP.NET, the request could finish early → task gets cancelled



public class TaskAwaitAsyncExample
{
    public static async Task Main()
    {
        Console.WriteLine("Starting Main method.");

        Task<int> task = LongRunningOperationAsync();

        Console.WriteLine("Doing other work in Main method...");

        int result = await task;

        Console.WriteLine($"Result from LongRunningOperationAsync: {result}");
        Console.WriteLine("Main method complete.");
    }

    private static async Task<int> LongRunningOperationAsync()
    {
        Console.WriteLine("Starting long-running operation...");
        await Task.Delay(3000); // Simulate a long-running operation
        Console.WriteLine("Long-running operation complete.");
        return 42;
    }
}