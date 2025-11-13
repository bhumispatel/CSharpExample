public class QueueOperation
{
    public static void Main()
    {
        Queue<int> callerIds = new Queue<int>();
        callerIds.Enqueue(1);
        callerIds.Enqueue(2);
        callerIds.Enqueue(3);
        callerIds.Enqueue(4);

        foreach (var id in callerIds)
            Console.WriteLine(id);
    
    Console.WriteLine("Total elements: {0}", callerIds.Count); //prints 4

    while (callerIds.Count > 0)
        Console.WriteLine(callerIds.Dequeue()); //prints 1,2,3,4

    Console.WriteLine("Total elements: {0}", callerIds.Count); //prints 0
	}
}