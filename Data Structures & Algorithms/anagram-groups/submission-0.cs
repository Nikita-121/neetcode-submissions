public class Solution {
    public List<List<string>> GroupAnagrams(string[] strs) {
        var result =  new List<List<string>>();
        Dictionary<string, List<string>> tracker= new();
        foreach(var str in strs){
            char[] arr = str.ToCharArray();
            Array.Sort(arr);
            var sortedStr = string.Join("", arr);
            if(!tracker.ContainsKey(sortedStr)){
                tracker[sortedStr] = new();
            }
            tracker[sortedStr].Add(str);

        }

        return tracker.Values.ToList();
    }
}
