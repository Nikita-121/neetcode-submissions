public class Solution {
    public int[] TopKFrequent(int[] nums, int k) {

        Dictionary<int, int> freqMap = new Dictionary<int, int>();
        foreach(var num in nums){
            if(freqMap.TryGetValue(num, out var count)){
                freqMap[num]=count+1;
            }
            else{
                freqMap.Add(num, 1);
            }
        }

        Dictionary<int, List<int>> revMap = new Dictionary<int, List<int>>();
        foreach(var num in freqMap.Keys){
            if(revMap.TryGetValue(freqMap[num], out var arr)){
                arr.Add(num);
            }
            else{
                List<int> ar = new List<int>();
                ar.Add(num);
                revMap.Add(freqMap[num],ar);
            }
        }
        
        List<int> sortedFreqs = revMap.Keys.ToList();
        sortedFreqs.Sort();
        List<int> res = new List<int>();
        for(int i=sortedFreqs.Count-1; res.Count<k; i--){
            var elements = revMap[sortedFreqs[i]];
            foreach(var e in elements){
                if(res.Count<k){
                    res.Add(e);
                }
            }
        }
        return res.ToArray();
    }
}
