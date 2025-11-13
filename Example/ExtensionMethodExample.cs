//The only difference between a regular static method and an extension method is 
//that the first parameter of the extension method specifies the type that it is going to operator on, preceded by the this keyword.
public class ExtensionMethodExample
{
    public static void Main()
    {
        string str = "Hello";
        Console.WriteLine(str.Length());
        int num = 10;
        Console.WriteLine(num.IsGreater(20));
    }

}
public static class ExtensionMethod
{
    public static int Length(this string str)
    {
        return str.Length;
    }
    public static Boolean IsGreater(this int num, int val)
    {
        return num > val;
    }
    
}
