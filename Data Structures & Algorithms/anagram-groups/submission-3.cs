public class Solution {
    public List<List<string>> GroupAnagrams(string[] strs) {
        Dictionary<string, List<String>> groups = new Dictionary<string, List<String>>();

        foreach(var str in strs){
            Dictionary<char,int> freqMap = new Dictionary<char,int>();
            foreach(var ch in str){
                if(freqMap.TryGetValue(ch, out int freq)){
                    freqMap[ch]=freq+1;
                }
                else{
                    freqMap.Add(ch, 1);
                }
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

    static string encode(Dictionary<char,int> freq){
        StringBuilder res = new StringBuilder();
        List<char> sorted = freq.Keys.ToList();
        sorted.Sort();
        for(int i=0; i<sorted.Count; i++){
            res.Append(sorted[i]);
            res.Append(freq[sorted[i]]);
        }

        return res.ToString();
    }
}
