using System;
using System.Linq;
using System.Collections.Generic;

					
public class ListLinqOperation
{
	delegate bool IsTeenAger(Student stud);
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

		foreach (var str in result)
		{
			Console.WriteLine(str);
		}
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

		var teenagerResult = students.Where(isTeenAger);

		foreach (var student in teenagerResult)
		{
			Console.WriteLine(student.Name);
		}
		//##########################################################################endregion


		//##########################################################################region
		//IsTeenAger delegate is defined outside the Main method
		IsTeenAger isTeenAgerCheck = s => s.Age > 12 && s.Age < 20;

		Student stud = new Student() { Age = 25 };

		Console.WriteLine("IsTeenAgerCheck: {0}", isTeenAgerCheck(stud));
		//##########################################################################endregion

	}
}

internal class Student
{
	public int Id { get; set; }
	public string Name { get; set; }
	public int Age { get; set; }
}