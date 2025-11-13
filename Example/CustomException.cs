using System.Text.RegularExpressions;

internal class StudentObj
{
    public int StudentID { get; set; }
    public string StudentName { get; set; }
}

[Serializable]
class InvalidStudentNameException : Exception
{
    public InvalidStudentNameException() { }

    public InvalidStudentNameException(string name)
        : base(String.Format("Invalid Student Name: {0}", name))
    {

    }
}

class CustomException
{
    static void Main(string[] args)
    {
        StudentObj newStudent = null;

        try
        {
            newStudent = new StudentObj();
            newStudent.StudentName = "James007";

            ValidateStudent(newStudent);
        }
        catch (InvalidStudentNameException ex)
        {
            Console.WriteLine(ex.Message);
        }
        TestRegex();
    }

    private static void ValidateStudent(StudentObj std)
    {
        Regex regex = new Regex("^[a-zA-Z]+$");
        //regex.IsMatch(std.StudentName); - return boolean true or false
        //regex.Match(std.StudentName); - return Match object
        //regex.Split(std.StudentName); - return string array
        //regex.Replace(std.StudentName, "*"); - return string
        //regex.Matches(std.StudentName); - return MatchCollection object

        if (!regex.IsMatch(std.StudentName))
            throw new InvalidStudentNameException(std.StudentName);
    }
    
    private static void TestRegex()
    {
        string text = "Cat and Dog and Bird";
        string pattern = @"\b\w+\b"; // matches words

        Console.WriteLine(Regex.IsMatch(text, pattern)); // True

        Match first = Regex.Match(text, pattern);
        Console.WriteLine(first.Value); // "Cat"

        MatchCollection all = Regex.Matches(text, pattern);
        foreach (Match m in all)
            Console.WriteLine(m.Value);
        // "Cat"
        // "and"
        // "Dog"
        // "and"
        // "Bird"
    }
}