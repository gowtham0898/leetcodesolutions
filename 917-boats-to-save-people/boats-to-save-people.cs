public class Solution {
    public int NumRescueBoats(int[] people, int limit) {
        
        Array.Sort(people);
        int l = 0;
        int r = people.Length -1;
        int boat = 0;
        while(l <= r){
          if(people[l]+people[r] <= limit){
            l++;
          }   
          r--;
          boat++;
        }
        return boat;
    }
}