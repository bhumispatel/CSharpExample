
public class RansomNote
{
    public bool CanConstruct(string ransomNote, string magazine)
    {
        Dictionary<char, int> magazineDic = new Dictionary<char, int>();

        foreach (char c in magazine)
        {
            if (!magazineDic.ContainsKey(c))
            {
                magazineDic[c] = 1;
            }
            else
            {
                magazineDic[c]++;
            }

        }

        foreach (char c in ransomNote)
        {
            if (!magazineDic.ContainsKey(c) || magazineDic[c] == 0)
            {
                return false;
            }
            magazineDic[c]--;
        }
        return true;
    }
}