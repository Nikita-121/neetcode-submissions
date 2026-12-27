public class Solution {
    public List<List<int>> ThreeSum(int[] nums) {
        var res = new List<List<int>>();
        HashSet<int> set = new HashSet<int>();
        Array.Sort(nums);

        for(int i=0; i<nums.Length; i++){
            int curr = nums[i];
            if(set.Contains(curr))
            continue;
            set.Add(curr);
            int l = i+1;
            int r=nums.Length-1;
            while(l<r){
                if(nums[l]+nums[r]+curr==0){
                    res.Add(new List<int>{curr, nums[l], nums[r]});
                    while(l+1<r && nums[l+1]==nums[l]) l++;
                    while(r-1>l && nums[r-1]==nums[r]) r--;
                    l++;
                    r--;
                }
                else if(nums[l]+nums[r]<-1*curr){
                    l++;
                }
                else{
                    r--;
                }
            }
        }
        return res;
        
    }
}
