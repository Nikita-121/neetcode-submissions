public class Solution {
    public int LongestConsecutive(int[] nums) {
        if(nums.Length==0) return 0;

        var startingAt = new Dictionary<int, int>();
        var endingAt = new Dictionary<int, int>();
        int msf = 1;

        foreach(var num in nums ){
            var flag1 = startingAt.TryGetValue(num, out var stIdx);
            var flag2 = endingAt.TryGetValue(num, out var endIdx);
            if(flag1 || flag2) continue;

            var rRange = startingAt.TryGetValue(num+1, out var r);
            var lRange = endingAt.TryGetValue(num-1, out var l);

            if(rRange && !lRange){
                startingAt.Remove(num+1);
                startingAt.Add(num, r);
                endingAt[r]=num;
                msf = Math.Max(msf, r-num+1);
            }
            else if(lRange && !rRange){
                endingAt.Remove(num-1);
                endingAt.Add(num, l);
                startingAt[l]=num;
                msf = Math.Max(msf, num-l+1);
            }
            else if(lRange && rRange){
                endingAt.Remove(num-1);
                startingAt.Remove(num+1);
                startingAt[l]=r;
                endingAt[r]=l;
                msf = Math.Max(msf, r-l+1);
            }
            else{
                startingAt.Add(num, num);
                endingAt.Add(num, num);
            }
        }
        return msf;
    }
}
