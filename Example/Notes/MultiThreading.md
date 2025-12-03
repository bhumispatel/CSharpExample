1. Task Parallel Library (TPL) — Core Methods
✅ Task.Run
Runs work on a thread-pool thread.

✅ Task.WhenAll
Runs tasks in parallel and waits for all to complete.

✅ Task.WhenAny
Waits for the first task to finish (doesn’t wait for the rest).

✅ Task.Delay
Non-blocking timer.
**********************************************************
⚡ 2. Parallel Class (High-performance CPU-bound)

✅ Parallel.ForEach
Parallel version of foreach loop.

✅ Parallel.ForEachAsync (.NET 6+)
The most modern approach (supports async inside loops).
************************************************************
🧵 3. Thread Class (Lower Level)

Thread.Start()
Thread.Join()
Thread.Sleep()
Thread.IsBackground
Thread.Priority
**********************************************************
🔒 4. Synchronization Primitives (Thread Safety)

Used to protect shared data when multiple threads access it.
lock
Monitor.Enter / Monitor.Exit
Semaphore & SemaphoreSlim

********************************************************
📦 5. Concurrent Collections

Thread-safe collections (VERY commonly used):

ConcurrentDictionary
ConcurrentBag
ConcurrentQueue
ConcurrentStack
BlockingCollection

********************************************************
🧠 6. Async/Await Helpers

🔄 ConfigureAwait(false)
Avoid capturing context (important in libraries).

⛔ CancellationToken / CancellationTokenSource
Used to cancel tasks safely.