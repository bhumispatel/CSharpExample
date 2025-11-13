// Action is a delegate type defined in the System namespace. An Action type delegate is the same as Func delegate except that the Action delegate doesn't return a value. In other words, an Action delegate can be used with a method that has a void return type
public class ActionDelegate
{
    public delegate void Print(int val);

    static void ConsolePrint(int i)
    {
        Console.WriteLine(i);
    }
    public static void Main()
    {
        Action<string> action = Console.WriteLine;
        action("Hello World");
        Print print = ConsolePrint;
        print(1);
    }
}