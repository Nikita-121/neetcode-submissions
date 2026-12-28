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
    public ListNode RemoveNthFromEnd(ListNode head, int n) {
        ListNode curr=head; int len=0;
        while(curr!=null){
            len+=1;
            curr=curr.next;
        }


        int idx = len-n;
        if(idx ==0){
            head=head.next;
            return head;
        }

        curr=head; int cnt=0;
        ListNode prev=null;

        while(cnt<idx){
            prev=curr;
            curr=curr.next;
            cnt++;
        }
        prev.next=curr?.next;

    return head;
        
    }
}  

