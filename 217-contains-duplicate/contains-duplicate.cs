public class Solution {
    public bool ContainsDuplicate(int[] nums) {
        HashSet<int> res = new();
        for(int i = 0; i < nums.Length; i++){
            if(!res.Add(nums[i])){
                return true;
            }
        }
        return false;
    }
}