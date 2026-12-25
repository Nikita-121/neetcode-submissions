class Solution:
    def isAnagram(self, s: str, t: str) -> bool:
        tracker_dict = dict()
        for ch in s:
            if ch in tracker_dict.keys():
                tracker_dict[ch] =tracker_dict[ch]+1
            else:
                tracker_dict[ch] = 1
        for ch in t:
            if ch in tracker_dict.keys():
                tracker_dict[ch] =tracker_dict[ch]-1
                if tracker_dict[ch] ==0:
                    tracker_dict.pop(ch)
            else:
                return False

        return True if len(tracker_dict.keys())==0 else False
        