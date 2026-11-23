public class Solution {
    public bool IsValid(string s) {
        var stack  = new Stack<char>();
        var pairs = new Dictionary<char, char> { { ')', '(' }, { ']', '[' }, { '}', '{' } };
        foreach(char element in s)
        {
            if(element == '(' || element == '[' || element == '{'){
                stack.Push(element);
            }
            else{
                if (stack.Count == 0 || stack.Pop() != pairs[element]) return false;
            }
        }
        return stack.Count == 0;
    }
}
