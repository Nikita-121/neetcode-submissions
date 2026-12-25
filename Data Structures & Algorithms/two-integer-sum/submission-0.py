class Solution:
    def twoSum(self, nums: List[int], target: int) -> List[int]:
        
        tracker_set = dict()
        for idx, num in enumerate(nums):
            if target - num in tracker_set.keys():
                return [tracker_set[target-num], idx]
            else:
                tracker_set[num] = idx
        return []