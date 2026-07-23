public class Solution {
    public bool IsValid(string s) {

        Stack<char> Parentheses = new Stack<char>();

        if(((s.Length)%2) != 0 )
        {
            return false;
        }


        for(int i =0; i < s.Length; i++)
        {
            if (s[i] == '[' || s[i] == '(' || s[i] == '{')
            {
             Parentheses.Push(s[i]);
            }
            
            else if((Parentheses.Count == 0) &&  (s[i] == ']' || s[i] == ')' || s[i] == '}'))
            {
                return false;

            }
            
            else if((Parentheses.Peek() == '[' && s[i] != ']') || (Parentheses.Peek() == '{' && s[i] != '}') || (Parentheses.Peek() == '(' && s[i] != ')') )
            {
                return false;

            }
            
            else
            {
                Parentheses.Pop();
            }
        }


        if(Parentheses.Count != 0)
        {
            return false;

        }

          return true;


        

        



    




        
    }
}
