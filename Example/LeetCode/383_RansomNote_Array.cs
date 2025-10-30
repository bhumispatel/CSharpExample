public class RansomNote_Array {
    public bool CanConstruct(string ransomNote, string magazine) {
       int[] count = new int[128];

       foreach(char c in magazine) {
        count[c]++;
       }

       foreach(char c in ransomNote) {
        if(count[c]-- <= 0) {
            return false;
        }
       }
    return true;   
    }
}