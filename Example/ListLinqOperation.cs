using System.Collections;



public class ListLinqOperation
{
	delegate bool IsTeenAger(Student stud);
	delegate bool IsYoungerThan(Student stud, int youngAge);
	delegate bool IsAdult(Student stud);
	public static void Main()
	{
		//##########################################################################region
		// string collection
		IList<string> stringList = new List<string>() {
			"C# Tutorials",
			"VB.NET Tutorials",
			"Learn C++",
			"MVC Tutorials" ,
			"Java"
		};

		// LINQ Method Syntax
		var result = stringList.Where(s => s.Contains("Tutorials"));
		stringList.Select(s => new {str = s, len = s.Length}).ToList().ForEach(s => Console.WriteLine("{0} {1}", s.str, s.len));

		foreach (var str in result)
		{
			Console.WriteLine(str);
		}
		//##########################################################################endregion
		//##########################################################################region
		string firstName = "James";
		string lastName = "Bond";
		string code = "007";
 
		string fullName = $"Mr. {firstName} {lastName}, Code: {code}";
		Console.WriteLine("fullname: {0}", fullName);
		//##########################################################################endregion

		//##########################################################################region
		//delegate and Lambda Expression
		Func<Student, bool> isTeenAger = stud => stud.Age > 12 && stud.Age < 20;

		List<Student> students = new List<Student>()
		{
			new Student() { Id = 1, Name = "John", Age = 15 },
			new Student() { Id = 2, Name = "Jane", Age = 18 },
			new Student() { Id = 3, Name = "Bob", Age = 22 },
			new Student() { Id = 4, Name = "Alice", Age = 14 }
		};

		// var teenagerResult = students.Where(isTeenAger);

		// foreach (var student in teenagerResult)
		// {
		// 	Console.WriteLine(student.Name);
		// }

		//students.Where(s => s.Age > 18).Select(s => s.Name).ToList().ForEach(s => Console.WriteLine("Age greater than 18: {0}", s));
		students.OrderBy(s => s.Age).ToList().ForEach(s => Console.WriteLine("Age: {0}", s.Age));
		var thenByResult = students.OrderBy(s => s.Name).ThenBy(s => s.Age).ToList();
		thenByResult.ForEach(s => Console.WriteLine("Name: {0}, Age: {1}", s.Name, s.Age));
		//GroupBy = execution is deferred
		var groupByResult = students.GroupBy(s => s.Age);
		foreach (var group in groupByResult)
		{
			Console.WriteLine("Age: {0}", group.Key);
			foreach (var student in group)
			{
				Console.WriteLine("Name: {0}", student.Name);
			}
		}
		//ToLookup = execution is immediate
		var toLookupResult = students.ToLookup(s => s.Age);
		foreach (var group in toLookupResult)
		{
			Console.WriteLine("Age: {0}", group.Key);
			foreach (var student in group)
			{
				Console.WriteLine("Name: {0}", student.Name);
			}
		}
		//##########################################################################endregion


		//##########################################################################region
		//IsTeenAger delegate is defined outside the Main method
		IsTeenAger isTeenAgerCheck = s => s.Age > 12 && s.Age < 20;

		Student stud = new Student() { Age = 25 };

		Console.WriteLine("IsTeenAgerCheck: {0}", isTeenAgerCheck(stud));
		//##########################################################################endregion
		//##########################################################################region
		//IsYoungerThan delegate is defined outside the Main method
		IsYoungerThan isYoungerThanCheck = (s, youngAge) => s.Age < youngAge;

		Student stud2 = new Student() { Age = 25 };

		Console.WriteLine("IsYoungerThanCheck: {0}", isYoungerThanCheck(stud2, 18));
		//###########################################################################endregion
		//###########################################################################region
		//IsAdult delegate is defined outside the Main method
		//Local variable
		IsAdult isAdultCheck = s =>
		{
			Console.WriteLine("checking for age");
			int age = 18;
			return s.Age >= age;
		};

		Student stud3 = new Student() { Age = 25 };

		Console.WriteLine("IsAdultCheck: {0}", isAdultCheck(stud3));
		//###########################################################################endregion
		//###########################################################################region
		IList mixedList = new ArrayList()
			{
				0,
				"One",
				"Two",
				3,
				new Student() { Id = 1, Name = "Bill" }
			};

		var stringResult = from s in mixedList.OfType<string>()
						   select s;
		foreach (var s in mixedList.OfType<string>())
		{
			Console.WriteLine(s);
		}

		mixedList.OfType<int>().ToList().ForEach(s => Console.WriteLine(s));

		//###########################################################################endregion
		//###########################################################################region
		// Student collection
		IList<string> strList1 = new List<string>() { 
			"One",
			"Two",
			"Three",
			"Four"
			};
		
		IList<string> strList2 = new List<string>() { 
			"One",
			"Two",
			"Five",
			"Six"
			};
		
		var innerJoinResult = strList1.Join(// outer sequence 
                      strList2,  // inner sequence 
                      str1 => str1,    // outerKeySelector
                      str2 => str2,  // innerKeySelector
                      (str1, str2) => str1);

		foreach (var str in innerJoinResult)
		{			
			Console.WriteLine("{0} ", str);
		}
		//###########################################################################endregion
	}
}

internal class Student
{
	public int Id { get; set; }
	public string Name { get; set; }
	public int Age { get; set; }
}