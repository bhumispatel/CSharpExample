using System.Collections;
//Push(T)	Inserts an item at the top of the stack.
//Peek()	Returns the top item from the stack.
//Pop()	Removes and returns items from the top of the stack.
//Contains(T)	Checks whether an item exists in the stack or not.
//Clear()	Removes all items from the stack.
public class StackOperation
{
	public static void Main()
	{
		Stack myStack = new Stack();
		myStack.Push(1);
		myStack.Push(2);
		myStack.Push(3);
		myStack.Push(4);
		
		Console.WriteLine("Number of elements in Stack: {0}", myStack.Count);
        Console.WriteLine(myStack.Peek()); // prints 4
        Console.WriteLine(myStack.Peek()); // prints 4
		
		while (myStack.Count > 0)
            Console.Write(myStack.Pop() + ",");
		
		Console.WriteLine();
		Console.WriteLine("Number of elements in Stack: {0}", myStack.Count);
	}
}