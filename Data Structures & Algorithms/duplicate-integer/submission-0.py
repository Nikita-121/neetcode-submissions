class Solution:
    def hasDuplicate(self, nums: List[int]) -> bool:
        tracker_set= set()
        for item in nums:
            if item in tracker_set:
                return True
            else:
                tracker_set.add(item)

        return False

         