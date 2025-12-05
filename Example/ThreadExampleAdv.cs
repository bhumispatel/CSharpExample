using System;
using System.Threading;
using System.Threading.Tasks;

class ThreadExampleAdv
{
    // Shared primitives
    static Mutex mutex = new Mutex();
    static Semaphore semaphore = new Semaphore(2, 2);
    static SemaphoreSlim semSlim = new SemaphoreSlim(2, 2);
    static AutoResetEvent autoEvent = new AutoResetEvent(false);
    static ManualResetEvent manualEvent = new ManualResetEvent(false);
    static ReaderWriterLockSlim rwLock = new ReaderWriterLockSlim();

    static int sharedValue = 0;

    static async Task Main()
    {
        Console.WriteLine("=== MULTI-THREADING DEMO START ===\n");

        MutexExample();
        SemaphoreExample();
        await SemaphoreSlimExample();
        AutoResetEventExample();
        ManualResetEventExample();
        ReaderWriterLockSlimExample();

        Console.WriteLine("\n=== MULTI-THREADING DEMO END ===");
        Console.ReadLine();
    }

    // ----------------------------------------------------------
    // 1. MUTEX
    // ----------------------------------------------------------
    static void MutexExample()
    {
        Console.WriteLine("\n--- MUTEX EXAMPLE ---");

        for (int i = 1; i <= 3; i++)
            new Thread(MutexWorker) { Name = $"MutexThread {i}" }.Start();
        
        Thread.Sleep(1500);
    }

    static void MutexWorker()
    {
        Console.WriteLine($"{Thread.CurrentThread.Name} waiting for mutex...");
        mutex.WaitOne();

        Console.WriteLine($"{Thread.CurrentThread.Name} acquired mutex.");
        Thread.Sleep(300);

        mutex.ReleaseMutex();
        Console.WriteLine($"{Thread.CurrentThread.Name} released mutex.");
    }

    // ----------------------------------------------------------
    // 2. SEMAPHORE
    // ----------------------------------------------------------
    static void SemaphoreExample()
    {
        Console.WriteLine("\n--- SEMAPHORE EXAMPLE ---");

        for (int i = 1; i <= 5; i++)
            new Thread(SemaphoreWorker).Start(i);
        
        Thread.Sleep(2000);
    }

    static void SemaphoreWorker(object id)
    {
        Console.WriteLine($"Thread {id} waiting for semaphore...");
        semaphore.WaitOne();

        Console.WriteLine($"Thread {id} entered semaphore (max 2)");
        Thread.Sleep(500);

        Console.WriteLine($"Thread {id} releasing semaphore");
        semaphore.Release();
    }

    // ----------------------------------------------------------
    // 3. SEMAPHORE SLIM (ASYNC)
    // ----------------------------------------------------------
    static async Task SemaphoreSlimExample()
    {
        Console.WriteLine("\n--- SEMAPHORE SLIM EXAMPLE ---");

        var tasks = new Task[4];
        for (int i = 0; i < 4; i++)
            tasks[i] = SemSlimWorker(i);

        await Task.WhenAll(tasks);
    }

    static async Task SemSlimWorker(int id)
    {
        Console.WriteLine($"Task {id} waiting for SemaphoreSlim...");
        await semSlim.WaitAsync();

        Console.WriteLine($"Task {id} entered SemaphoreSlim (max 2)");
        await Task.Delay(300);

        Console.WriteLine($"Task {id} releasing SemaphoreSlim");
        semSlim.Release();
    }

    // ----------------------------------------------------------
    // 4. AUTO RESET EVENT
    // ----------------------------------------------------------
    static void AutoResetEventExample()
    {
        Console.WriteLine("\n--- AUTO RESET EVENT EXAMPLE ---");

        new Thread(AutoEventWorker).Start();
        new Thread(AutoEventWorker).Start();

        Thread.Sleep(500);
        Console.WriteLine("Main thread sends first AutoResetEvent signal");
        autoEvent.Set(); // releases ONE thread

        Thread.Sleep(500);
        Console.WriteLine("Main thread sends second AutoResetEvent signal");
        autoEvent.Set(); // releases second thread

        Thread.Sleep(500);
    }

    static void AutoEventWorker()
    {
        Console.WriteLine($"Thread {Thread.CurrentThread.ManagedThreadId} waiting (AutoResetEvent)...");
        autoEvent.WaitOne();
        Console.WriteLine($"Thread {Thread.CurrentThread.ManagedThreadId} resumed.");
    }

    // ----------------------------------------------------------
    // 5. MANUAL RESET EVENT
    // ----------------------------------------------------------
    static void ManualResetEventExample()
    {
        Console.WriteLine("\n--- MANUAL RESET EVENT EXAMPLE ---");

        for (int i = 0; i < 3; i++)
            new Thread(ManualEventWorker).Start();

        Thread.Sleep(1000);

        Console.WriteLine("Main thread signals ManualResetEvent (all workers continue!)");
        manualEvent.Set();
        Thread.Sleep(500);

        manualEvent.Reset(); // optional
    }

    static void ManualEventWorker()
    {
        Console.WriteLine($"Thread {Thread.CurrentThread.ManagedThreadId} waiting (ManualResetEvent)...");
        manualEvent.WaitOne();
        Console.WriteLine($"Thread {Thread.CurrentThread.ManagedThreadId} resumed.");
    }

    // ----------------------------------------------------------
    // 6. READER WRITER LOCK SLIM
    // ----------------------------------------------------------
    static void ReaderWriterLockSlimExample()
    {
        Console.WriteLine("\n--- READER WRITER LOCK SLIM EXAMPLE ---");

        new Thread(ReadWorker).Start();
        new Thread(ReadWorker).Start();
        new Thread(WriteWorker).Start();

        Thread.Sleep(1000);
    }

    static void ReadWorker()
    {
        rwLock.EnterReadLock();
        Console.WriteLine($"Reader {Thread.CurrentThread.ManagedThreadId} reading sharedValue={sharedValue}");
        Thread.Sleep(300);
        rwLock.ExitReadLock();
    }

    static void WriteWorker()
    {
        Thread.Sleep(200);
        rwLock.EnterWriteLock();

        sharedValue++;
        Console.WriteLine($"Writer updated sharedValue={sharedValue}");
        Thread.Sleep(300);

        rwLock.ExitWriteLock();
    }
}
