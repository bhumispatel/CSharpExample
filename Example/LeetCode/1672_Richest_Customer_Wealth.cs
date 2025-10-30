/// <summary>
/// LeetCode Problem 1672: Richest Customer Wealth
/// </summary>
public class Solution {
    /// <summary>
    /// Calculates the maximum wealth among all customers.
    /// A customer's wealth is the sum of money they have in all their bank accounts.
    /// </summary>
    /// <param name="accounts">An m x n integer grid where accounts[i][j] is the amount of money 
    /// the i-th customer has in the j-th bank.</param>
    /// <returns>The wealth that the richest customer has.</returns>
    /// <example>
    /// Example 1:
    /// Input: accounts = [[1,2,3],[3,2,1]]
    /// Output: 6
    /// Explanation: Both customers have wealth = 6
    /// 
    /// Example 2:
    /// Input: accounts = [[1,5],[7,3],[3,5]]
    /// Output: 10
    /// Explanation: 2nd customer has wealth = 10
    /// </example>
    public int MaximumWealth(int[][] accounts)
    {
        int maxWealth = 0;
        foreach (int[] person in accounts)
        {
            int total = 0;
            foreach (int amount in person)
            {
                total += amount;
            }
            maxWealth = total > maxWealth ? total : maxWealth;
        }
        return maxWealth;
    }
}