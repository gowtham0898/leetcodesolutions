public class Solution {
    public int[] TwoSum(int[] nums, int target) {
        Dictionary<int,int> res = new();

        for(int i = 0; i < nums.Length;i++){
            int dif = target - nums[i];

            if(res.ContainsKey(dif)){
                return new int[]{res[dif],i};
            } 
            res[nums[i]] = i;
        }

        return new int[]{0,0};
    }
}