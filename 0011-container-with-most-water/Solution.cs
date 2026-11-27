public class Solution {
    public int MaxArea(int[] height) {
        int left = 0;
        int right = height.Length-1;
        int best = 0;

        while (left < right) {
            int area = (right - left) * Math.Min(height[left], height[right]);
            best = Math.Max(area, best);

            if (height[left] < height[right]) left++;
            else right--;
        }
        return best;
    }
}
