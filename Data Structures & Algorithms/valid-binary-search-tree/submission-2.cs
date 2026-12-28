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
    public bool IsValidBST(TreeNode root) {
        return validBST(root, long.MinValue, long.MaxValue);
    }

    bool validBST(TreeNode root, long l, long r){

        if(root==null) return true;

        return root.val<r && root.val>l && validBST(root.left, l, root.val) && validBST(root.right, root.val, r);
    }
}
