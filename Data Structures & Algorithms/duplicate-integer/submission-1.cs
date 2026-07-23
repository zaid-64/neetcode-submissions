public class Solution
{
public bool hasDuplicate(int[] nums)
{
List<int> Temp = new List<int>();

for(int i = 0; i < nums.Length; i++)
{
    if(Temp.Contains(nums[i]))
    {
        return true;
        
    }
    else
    {
        Temp.Add(nums[i]);
    }
   
}
return false;
}
}