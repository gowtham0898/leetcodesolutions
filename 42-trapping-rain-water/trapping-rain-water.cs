public class Solution {
    public int Trap(int[] height) {
        if(height == null || height.Length == 0) return 0;

        int l = 0;
        int r = height.Length -1;
        int max_left = height[l];
        int max_right = height[r];
        int res = 0;
        while(l < r){
            if(max_left < max_right){
                l++;
                max_left = Math.Max(max_left, height[l]);
                res+= max_left -  height[l];
            }
            else{
                r--;
                max_right = Math.Max(max_right, height[r]);
                res+= max_right -  height[r];
            }
        }
        return res;

    }
}