/// <summary>
/// Definition for singly-linked list node.
/// </summary>
public class ListNode
{
    public int val;
    public ListNode next;
    public ListNode(int val = 0, ListNode next = null)
    {
        this.val = val;
        this.next = next;
    }
}
 
/// <summary>
/// LeetCode Problem 876: Middle of the Linked List
/// </summary>
public class MiddleOfLinkedList {
    /// <summary>
    /// Finds the middle node of a singly linked list using the slow and fast pointer technique.
    /// If there are two middle nodes, returns the second middle node.
    /// </summary>
    /// <param name="head">The head node of the linked list</param>
    /// <returns>The middle node of the linked list</returns>
    /// <example>
    /// Example 1:
    /// Input: head = [1,2,3,4,5]
    /// Output: [3,4,5]
    /// Explanation: The middle node of the list is node 3.
    /// 
    /// Example 2:
    /// Input: head = [1,2,3,4,5,6]
    /// Output: [4,5,6]
    /// Explanation: Since the list has two middle nodes with values 3 and 4, we return the second one which is node 4.
    /// </example>
    public ListNode MiddleNode(ListNode head) {
        ListNode slow = head;
        ListNode fast = head;
        while(fast != null && fast.next != null) {
            slow = slow.next;
            fast = fast.next.next;
        }
        return slow;
        
    }
}