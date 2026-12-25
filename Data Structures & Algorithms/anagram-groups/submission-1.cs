public class Solution {
    public List<List<string>> GroupAnagrams(string[] strs) {
        Dictionary<string, List<String>> groups = new Dictionary<string, List<String>>();

        foreach(var str in strs){
            int[] freqMap = new int[26];
            foreach(var ch in str){
                freqMap[ch-97]++;
            }
            var encodedStr = encode(freqMap);
            if(groups.TryGetValue(encodedStr, out List<string> group)){
                group.Add(str);
            }
            else{
                List<string> arr = new List<string>();
                arr.Add(str);
                groups.Add(encodedStr, arr);
            }
        }


        return groups.Values.ToList();
        
    }

    static string encode(int[] freq){
        StringBuilder res = new StringBuilder();
        for(int i=0; i<freq.Length; i++){
            if(freq[i]==0) continue;
            res.Append((char)(97+i));
            res.Append(freq[i]);
        }

        return res.ToString();
    }
}
