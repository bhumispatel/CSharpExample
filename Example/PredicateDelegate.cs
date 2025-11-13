public class PredicateDelegate
{
    public delegate bool Predicate<T>(T obj);
    public delegate void Print(int value);
    static bool IsUpperCase(string str)
    {
        return str.Equals(str.ToUpper());
    }

    public static void Main()
    {
        Predicate<int> isEven = x => x % 2 == 0;
        Predicate<string> isUpperCase = IsUpperCase;
        Console.WriteLine(isEven(2));
        Console.WriteLine(isUpperCase("Hello"));
        //anonymous method
        Print print = delegate(int val)
        {
            Console.WriteLine("Inside Anonymous method. Value: {0}", val);
        };
        print(100);
    }
}