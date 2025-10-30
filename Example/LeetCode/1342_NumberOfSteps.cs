/// <summary>
/// LeetCode Problem 1342: Number of Steps to Reduce a Number to Zero
/// </summary>
public class NumberOfSteps {
    /// <summary>
    /// Calculates the number of steps required to reduce a number to zero.
    /// In each step: if the number is even, divide it by 2; if odd, subtract 1.
    /// </summary>
    /// <param name="num">The starting integer to reduce to zero</param>
    /// <returns>The number of steps required to reach zero</returns>
    /// <example>
    /// Example 1:
    /// Input: num = 14
    /// Output: 6
    /// Explanation: 14 → 7 → 6 → 3 → 2 → 1 → 0
    /// 
    /// Example 2:
    /// Input: num = 8
    /// Output: 4
    /// Explanation: 8 → 4 → 2 → 1 → 0
    /// 
    /// Example 3:
    /// Input: num = 123
    /// Output: 12
    /// </example>
    public int NumberOfStepsMethod(int num) {
        int steps = 0;
        int temp = num;
        while(temp != 0) 
        {
            if(temp%2 == 0)
            {
                temp = temp/2;
            }
            else{
                temp = temp-1;
            }
            steps++;
        }
        return steps;
    }
}