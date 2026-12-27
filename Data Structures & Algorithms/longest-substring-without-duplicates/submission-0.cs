public class Solution {
    public int LengthOfLongestSubstring(string s) {
        if(s.Length==0) return 0;
        HashSet<char> set = new HashSet<char>();
        int l=0, r=0;
        int res =1;

        while(l<=r && r<s.Length){
            if(!set.Contains(s[r])){
                res=Math.Max(res, r-l+1);
                set.Add(s[r]);
                r++;
            }
            else{
                while(s[l]!=s[r]) {
                    set.Remove(s[l]);
                    l++;
                }
                set.Remove(s[l]);
                l++;
            }
        }

        return res;

    }
}
