// Usage of Tuple
// Tuples can be used in the following scenarios:

// When you want to return multiple values from a method without using ref or out parameters.
// When you want to pass multiple values to a method through a single parameter.
// When you want to hold a database record or some values temporarily without creating a separate class.
// Tuple Limitations:
// The Tuple is a reference type and not a value type. It allocates on heap and could result in CPU intensive operations.
// The Tuple is limited to include eight elements. You need to use nested tuples if you need to store more elements. However, this may result in ambiguity.
// The Tuple elements can be accessed using properties with a name pattern Item<elementNumber>, which does not make sense.
public class TupleOperation
{
    public static void Main()
    {
        Tuple<int, string> tuple = Tuple.Create(1, "one");
        Display(tuple);

        // ValueTuple
        ValueTuple<int, string, string> person1 = (1, "Bill", "Gates");
        Console.WriteLine(person1.Item1); // returns 1
        Console.WriteLine(person1.Item2); // returns "Bill"
        Console.WriteLine(person1.Item3); // returns "Gates"

         var person = GetPerson();
         Console.WriteLine("{0}, {1}, {2}", person.Item1, person.Item2, person.Item3);
    }

    public static void Display(Tuple<int, string> tuple)
    {
        Console.WriteLine(tuple.Item1);
        Console.WriteLine(tuple.Item2);
    }
    static (int, string, string) GetPerson() 
    {
        return (1, "Bill", "Gates");
    }
}