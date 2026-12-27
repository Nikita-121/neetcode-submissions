public class Solution {
    public int MaxArea(int[] heights) {
        if(heights.Length<2){
            return 0;
        }
        int res = 0;
        int l=0, r= heights.Length-1;
        while(l<r){
            if(heights[l]<=heights[r]){
                res=Math.Max(res, heights[l]*(r-l));
                l++;
            }
            else{
                res=Math.Max(res, heights[r]*(r-l));
                r--;
            }
        }
    return res;

    }

}
