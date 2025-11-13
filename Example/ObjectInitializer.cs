public class ObjectInitializer
{
    public static void Main()
    {
        Console.WriteLine("Object Initializer");

        Person person = new Person()
        {
            Name = "John",
            Age = 30
        };
        List<Person> persons = new List<Person>()
        {
            new Person()
            {
                Name = "Bhumi",
                Age = 30
            },
            new Person()
            {
                Name = "Shri",
                Age = 25
            }
        };
        Console.WriteLine("-----------------");
        Console.WriteLine("Name: " + person.Name);
        Console.WriteLine("Age: " + person.Age);
        
        Console.WriteLine("-----------------");
        foreach (Person p in persons)
        {
            Console.WriteLine("Name: " + p.Name);
            Console.WriteLine("Age: " + p.Age);
        }
    }


    private class Person
    {
        public string Name { get; set; }
        public int Age { get; set; }
    }
}

