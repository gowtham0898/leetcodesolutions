public class Solution {
    public bool IsAnagram(string s, string t) {
        if(s.Length != t.Length){
            return false;
        }
        int[] res = new int[26];

        foreach(char ch in s){
            res[ch - 'a']++;
        }
          foreach(char ch1 in t){
            res[ch1 - 'a']--;
        }
        for(int i = 0; i < 26;i++){
            if(res[i] != 0){
                return false;
            }
        }

        return true;
    }
}