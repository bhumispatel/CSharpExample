/// <summary>
/// LeetCode 1480: Running Sum of 1d Array
/// Given an array nums, return the running sum where runningSum[i] = sum(nums[0]…nums[i])
/// 
/// Example 1:
/// Input: nums = [1,2,3,4]
/// Output: [1,3,6,10]
/// 
/// Example 2:
/// Input: nums = [1,1,1,1,1]
/// Output: [1,2,3,4,5]
/// 
/// Example 3:
/// Input: nums = [3,1,2,10,1]
/// Output: [3,4,6,16,17]
/// 
/// Constraints:
/// - 1 <= nums.length <= 1000
/// - -10^6 <= nums[i] <= 10^6
/// </summary>
public class RunningSum {
    /// <summary>
    /// Calculates the running sum of an array
    /// Time Complexity: O(n)
    /// Space Complexity: O(n)
    /// </summary>
    /// <param name="nums">Input array of integers</param>
    /// <returns>Array containing running sum at each position</returns>
    public int[] RunningSumMethod(int[] nums) {
        int[] result = new int[nums.Length];
        result[0] = nums[0];
        
        for(int i = 1; i < nums.Length; i++) {
            result[i] = nums[i] + result[i-1];
        }
        
        return result;
    }
}