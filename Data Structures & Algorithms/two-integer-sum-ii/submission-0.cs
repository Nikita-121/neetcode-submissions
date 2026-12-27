public class Solution {
    public int[] TwoSum(int[] numbers, int target) {
        int l = 0, r = numbers.Length-1;
        var arr=numbers;
        while(l<r ){
            if(arr[l]+arr[r]<target){
                l++;
            }
            else if (arr[l]+arr[r]>target){
                r--;
            }
            else{
                return new int[2]{l+1,r+1};
            }
        }
                return new int[2]{l+1,r+1};
    }
}
