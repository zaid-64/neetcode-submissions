public class Solution {
    public int TimeRequiredToBuy(int[] tickets, int k) {
        Queue<int> BuyTickts = new Queue<int>();
        for(int i = 0; i < tickets.Length; i++) 
        {
            BuyTickts.Enqueue(i);
        }

        int time = 0;
        while(tickets[k]!=0)
        {
            int temp = BuyTickts.Peek();
            if(tickets[temp] != 0)
            {
            BuyTickts.Dequeue();
            BuyTickts.Enqueue(temp);
            tickets[temp] = tickets[temp] - 1;
            time++;
            }
            else
            {
               BuyTickts.Dequeue(); 
            }

        }

        return time;

        
    }
}