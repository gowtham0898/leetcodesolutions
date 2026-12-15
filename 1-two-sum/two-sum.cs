public class Solution {
    public int[] TwoSum(int[] nums, int target) {
        Dictionary<int,int> res = new();

        for(int i = 0; i < nums.Length;i++){
            int dif = target - nums[i];

            if(res.TryGetValue(dif,out int index)){
                return new int[]{index,i};
            } 
            res[nums[i]] = i;
        }

        return new int[]{0,0};
    }
}