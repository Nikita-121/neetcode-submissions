public class Solution {
    public int[] TwoSum(int[] nums, int target) {
        Dictionary<int, int> map = new Dictionary<int, int>();
        int[] res = new int[2];
        int i=0;
        foreach(var num in nums){
            if(map.TryGetValue(target-num, out int idx)){
                res[0]=i<idx?i:idx;
                res[1]=i>=idx?i:idx;
                return res;
            }
            if(!map.ContainsKey(num)) map.Add(num, i);
            i++;
        }
        return res;

    }
}
