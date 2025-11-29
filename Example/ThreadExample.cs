public class ThreadExample
{
    public static void Main()
    {
        Console.WriteLine("Main method started");

        System.Threading.Thread thread = new System.Threading.Thread(() =>
        {
            Console.WriteLine("Thread started");
            System.Threading.Thread.Sleep(1000);
            Console.WriteLine("Thread Completed");
        });

        thread.Start();
        // **************** //

         System.Threading.Thread thread2 = new System.Threading.Thread(DoWork);
         thread2.Start();
    }
    public static void DoWork()
    {
        Console.WriteLine("Thread2 started");
        System.Threading.Thread.Sleep(1000);
        Console.WriteLine("Thread2 Completed");
    }
}