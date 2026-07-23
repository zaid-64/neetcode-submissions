public class Solution {
    public int[] TwoSum(int[] nums, int target) {
        
        Dictionary<int, int> Nums = new Dictionary<int, int>();
        for(int i = 0; i <= nums.Length; i++)
        {
            int currentNumber = nums[i];
            int cpmplement = target - currentNumber ;
            
            if(Nums.ContainsKey(cpmplement))
            {
              return new int[] { Nums[cpmplement], i };
            }

            if (!Nums.ContainsKey(currentNumber))
            {
                Nums.Add(currentNumber, i);
            }
        }

        return new int[0];
        

    

    }
}
