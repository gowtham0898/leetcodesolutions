public class Solution {
    public int MaxProfit(int[] prices) {
        int buy = prices[0];
        int proft = 0;
        for(int i = 1; i < prices.Length; i++){
            int cur_profit = prices[i]-buy;
            buy = Math.Min(buy, prices[i]); 
            proft = Math.Max(proft, cur_profit);  
        }
        return proft;
    }
}