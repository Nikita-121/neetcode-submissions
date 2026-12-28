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
    public ListNode MergeTwoLists(ListNode list1, ListNode list2) {
        ListNode head1 = list1, head2=list2, curr=null, head = null;
        if(head1==null && head2!=null) return head2;
        if(head2==null && head1!=null) return head1;

        while(head1!=null && head2!=null){
            if(head1.val<=head2.val){
                if(curr!=null) curr.next=head1;
                curr=head1;
                head1=head1.next;
                
            }
            else{
                if(curr!=null) curr.next=head2;
                curr=head2;
                head2=head2.next;
            }
            if(head==null)
            head=curr;

        }
        if(head1==null && head2!=null){
            Console.WriteLine($"Curr: {curr.val} ,Head2: {head2.val}");
            curr.next=head2;
        }
        else if(head2==null && head1!=null){
            Console.WriteLine($"Curr: {curr.val} ,Head1: {head1.val}");
            curr.next = head1;
        }

        return head;
    }
}