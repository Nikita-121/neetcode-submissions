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
    public void ReorderList(ListNode head) {
        if(head==null || head.next==null || head.next.next==null) return;
        ListNode slow= head, fast=head, h1=head, h2=null;

        while(fast.next!=null && fast.next.next!=null){
            slow=slow.next;
            fast=fast.next.next;
        }
        h2=slow.next;
        slow.next=null;
        h2=reverse(h2);

        // Console.WriteLine($"Head1 {h1?.val} Head2 {h2?.val}");
        ListNode first = h1;
ListNode second = h2;

while (second != null) {
    ListNode firstNext = first.next;
    ListNode secondNext = second.next;

    first.next = second;
    second.next = firstNext;

    first = firstNext;
    second = secondNext;
}
        return;

    }

    ListNode reverse(ListNode head){
        // Console.WriteLine($"Head {head?.val}");
        if(head.next==null){
            return head;
        }
        ListNode curr = head, prev=null;
        while(curr!=null){
            var next = curr.next;
            curr.next=prev;
            prev=curr;
            curr=next;
        }
        // Console.WriteLine($"Head {prev?.val}, next {prev?.next?.val}");
        return prev;
    }
}
