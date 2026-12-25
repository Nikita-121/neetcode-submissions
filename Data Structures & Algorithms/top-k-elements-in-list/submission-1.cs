public class Solution {
    public int[] TopKFrequent(int[] nums, int k) {

        Dictionary<int, int> freqMap = new Dictionary<int, int>();
        var maxHeap = new PriorityQueue<int, int>(Comparer<int>.Create((a,b)=>b.CompareTo(a)));
        foreach(var num in nums){
            if(freqMap.TryGetValue(num, out var count)){
                freqMap[num]=count+1;
            }
            else{
                freqMap.Add(num, 1);
            }
        }

        foreach(var num in freqMap.Keys){
           maxHeap.Enqueue(num, freqMap[num]);
        }

        int[] res = new int[k];
        int i=0;
        foreach(var r in res){          
            res[i]=maxHeap.Dequeue();
            i++;
        }
        return res;
    }
}
