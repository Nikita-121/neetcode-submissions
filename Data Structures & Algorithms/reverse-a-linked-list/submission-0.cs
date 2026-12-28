/**
 * Definition for singly-linked list.
 * public class ListNode {
 *     public int val;
 *     public ListNode next;
 *     public ListNode(int val=0, ListNode next=null) {
 *         this.val = val;
 *         this.next = next;
 *     }
 * }
 */
 
public class Solution {
    public ListNode ReverseList(ListNode head) {
        if(head==null) return null;        
        ListNode curr= head, next = head.next, next2next = null, prev = null;
        while(next!=null){
            curr.next=prev;
            next2next = next.next;
            next.next=curr;
            prev=curr;
            curr=next;
            next=next2next;
        }
        curr.next=prev;
        return curr;
    }
}
