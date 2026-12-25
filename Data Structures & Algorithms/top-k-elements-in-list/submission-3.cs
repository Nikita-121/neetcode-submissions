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
        
        List<int>[] freqs=new List<int>[nums.Length];
        foreach(var num in freqMap.Keys){
           int freq=freqMap[num];
           if(freqs[freq-1]==null)
           freqs[freq-1]=new List<int>();
           freqs[freq-1].Add(num);
        }
        
        List<int> res = new List<int>();
        for(int i=nums.Length-1;res.Count<k;i--){
            while(freqs[i]!=null && res.Count<k && freqs[i].Count>0){
                Console.WriteLine(freqs[i][freqs[i].Count-1]);
                res.Add(freqs[i][freqs[i].Count-1]);
                freqs[i].RemoveAt(freqs[i].Count-1);
            }
        }
        return res.ToArray();
    }
}
