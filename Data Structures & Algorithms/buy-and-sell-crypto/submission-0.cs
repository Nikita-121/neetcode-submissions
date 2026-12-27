public class Solution {
    public int MaxProfit(int[] prices) {
        if(prices.Length==0) return 0;
        int maxsf = prices[prices.Length-1];
        int i=prices.Length-2;
        int res=0;

        while(i>=0){{}
            if(prices[i]<maxsf){
                res=Math.Max(res, maxsf-prices[i]);
            }
            else{
                maxsf=prices[i];
            }
            i--;
        }
        return res;
    }
}
