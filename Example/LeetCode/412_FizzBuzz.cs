/// <summary>
/// LeetCode Problem 412: Fizz Buzz
/// </summary>
public class FizzBuzz {
    /// <summary>
    /// Returns a string array (1-indexed) where each element follows the FizzBuzz rules:
    /// - "FizzBuzz" if the number is divisible by both 3 and 5
    /// - "Fizz" if the number is divisible by 3
    /// - "Buzz" if the number is divisible by 5
    /// - The number as a string if none of the above conditions are true
    /// </summary>
    /// <param name="n">The upper limit of the range (1 to n)</param>
    /// <returns>A list of strings following the FizzBuzz rules</returns>
    /// <example>
    /// Example 1:
    /// Input: n = 3
    /// Output: ["1","2","Fizz"]
    /// 
    /// Example 2:
    /// Input: n = 5
    /// Output: ["1","2","Fizz","4","Buzz"]
    /// 
    /// Example 3:
    /// Input: n = 15
    /// Output: ["1","2","Fizz","4","Buzz","Fizz","7","8","Fizz","Buzz","11","Fizz","13","14","FizzBuzz"]
    /// </example>
    public IList<string> FizzBuzzMethod(int n)
    {
        IList<string> output = new List<string>();

        for (int i = 1; i <= n; i++)
        {
            if (i % 3 == 0 && i % 5 == 0)
            {
                output.Add("FizzBuzz");
            }
            else if (i % 3 == 0)
            {
                output.Add("Fizz");
            }
            else if (i % 5 == 0)
            {
                output.Add("Buzz");
            }
            else
            {
                output.Add(i.ToString());
            }
        }
        //Console.WriteLine(output);
        return output;
    }
}