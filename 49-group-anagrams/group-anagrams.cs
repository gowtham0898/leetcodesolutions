public class Solution {
    public IList<IList<string>> GroupAnagrams(string[] strs) {
        Dictionary<string,List<string>> res = new();

        foreach(var str in strs){
            int[] cha = new int[26];
            foreach(char ch in str){
                cha[ch - 'a']++;
            }
            string cha_str = string.Join(",",cha);
            if(res.ContainsKey(cha_str)){
                res[cha_str].Add(str);
            }
            else{
                res[cha_str] = new List<string>{str};
            }
        }

        return res.Values.ToList<IList<string>>();
    }
}