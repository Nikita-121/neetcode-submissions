public class Solution {
    public bool IsAnagram(string s, string t) {
        int[] arr = new int[26];

        foreach(var ch in s){
            arr[ch-97]++;
        }

        foreach(var ch in t){
            arr[ch-97]--;
        }

        foreach(var cnt in arr){
            if(cnt!=0){
                return false;
            }
        }

        return true;
    }
}
