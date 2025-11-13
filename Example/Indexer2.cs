// In C#, indexers provide a clean and intuitive way to access elements of a class or struct using array-like syntax. 
// They are a special type of property that lets you index instances of a class just like arrays or collections. Here are the main benefits of using indexers:
public class Indexer2
{
	private string[] books = new string[5];

	// Indexer declaration
	public string this[int index]
	{
		get
		{
			if (index < 0 || index >= books.Length)
				throw new IndexOutOfRangeException("Invalid index");
			return books[index];
		}
		set
		{
			if (index < 0 || index >= books.Length)
				throw new IndexOutOfRangeException("Invalid index");
			books[index] = value;
		}
	}

	public static void Main()
	{
		Indexer2 library = new Indexer2();

		// Using the indexer to set values
		library[0] = "The Hobbit";
		library[1] = "1984";
		library[2] = "Brave New World";

		// Using the indexer to get values
		Console.WriteLine(library[0]); // Output: The Hobbit
		Console.WriteLine(library[1]); // Output: 1984
	}
}