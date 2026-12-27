
public class Solution {
    public int CharacterReplacement(string s, int k) {
        int n = s.Length;
        if (n == 0) return 0;

        var intervalsMap =
            new Dictionary<char, List<(int Low, int High)>>();

        // Step 1: Build consecutive character intervals.
        int i = 0;

        while (i < n) {
            int start = i;
            char ch = s[i];

            while (i < n && s[i] == ch) {
                i++;
            }

            if (!intervalsMap.ContainsKey(ch)) {
                intervalsMap[ch] =
                    new List<(int Low, int High)>();
            }

            intervalsMap[ch].Add((start, i - 1));
        }

        int maxWindow = 0;

        // Step 2: For each character, merge intervals.
        foreach (var intervals in intervalsMap.Values) {
            int l = 0;
            int opsUsed = 0;

            for (int r = 0; r < intervals.Count; r++) {

                // Cost of including the new interval.
                if (r > 0) {
                    opsUsed += intervals[r].Low
                             - intervals[r - 1].High - 1;
                }

                // Shrink until we satisfy the budget.
                while (opsUsed > k) {
                    opsUsed -= intervals[l + 1].Low
                             - intervals[l].High - 1;
                    l++;
                }

                // Length from beginning of first interval
                // to end of last interval.
                int span = intervals[r].High
                         - intervals[l].Low + 1;

                // Use remaining operations to extend
                // outside the current interval span.
                int remaining = k - opsUsed;

                int candidate = span
                    + Math.Min(remaining, n - span);

                maxWindow = Math.Max(maxWindow, candidate);
            }
        }

        return maxWindow;
    }
}
