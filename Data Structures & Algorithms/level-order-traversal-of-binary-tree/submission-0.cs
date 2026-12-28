/**
 * Definition for a binary tree node.
 * public class TreeNode {
 *     public int val;
 *     public TreeNode left;
 *     public TreeNode right;
 *     public TreeNode(int val=0, TreeNode left=null, TreeNode right=null) {
 *         this.val = val;
 *         this.left = left;
 *         this.right = right;
 *     }
 * }
 */
 
public class Solution {
    public List<List<int>> LevelOrder(TreeNode root) {
        if(root==null)
        return new List<List<int>>();

        List<List<int>> res = new List<List<int>>();
        res.Add(new List<int>{root.val});
        var llist = LevelOrder(root.left);
        var rlist = LevelOrder(root.right);
        int l=0, r=0;
        while(l<llist.Count && r<rlist.Count){
            res.Add(llist[l].Concat(rlist[r]).ToList());
            l++;
            r++;
        }
         while(l<llist.Count) {
            res.Add(llist[l]);
            l++;
         }
          while(r<rlist.Count) {
            res.Add(rlist[r]);
            r++;
         }
         return res;
    }


}
