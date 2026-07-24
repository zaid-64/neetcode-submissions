public class Solution
{
public bool hasDuplicate(int[] nums)
{
HashSet<int> Temp = new HashSet<int>();

for(int i = 0; i < nums.Length; i++)
{
    if(!Temp.Add(nums[i])) 
    {
        return true;
    }
   
}
return false;
}
}