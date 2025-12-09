Console.WriteLine(Solution.Calculate("-1 + (2 + 3)"));        // 4
Console.WriteLine(Solution.Calculate(" 2-1 + 2 "));            // 3
Console.WriteLine(Solution.Calculate("(1+(4+5+2)-3)+(6+8)"));  // 23
Console.WriteLine(Solution.Calculate("- (3 + (4 + 5))"));      // -12
Console.WriteLine(Solution.Calculate("1-(-(-(-2)))"));         // -1

public class Solution
{
    public static int Calculate(string s)
    {
        var numStack = new Stack<int>();
        var opStack = new Stack<char>();

        var num = 0;
        var sign = 1; // 1 means +, -1 means -
        var result = 0;

        for (var i = 0; i < s.Length; i++)
        {
            char c = s[i];

            if (char.IsDigit(c))
            {
                num = num * 10 + (c - '0');
            }
            else if (c == '+' || c == '-')
            {
                // Apply previous sign to current number and add to result
                result += sign * num;
                num = 0;
                sign = c == '+' ? 1 : -1;
            }
            else if (c == '(')
            {
                // Push current result and sign onto stacks
                numStack.Push(result);
                opStack.Push(sign == 1 ? '+' : '-'); // store the sign before '('
                result = 0;
                sign = 1;
            }
            else if (c == ')')
            {
                // Finish current number inside parentheses
                result += sign * num;
                num = 0;

                // Apply the sign before '('
                char prevSign = opStack.Pop();
                result = prevSign == '+' ? result : -result;

                // Add to previous result
                if (numStack.Count > 0)
                    result += numStack.Pop();
            }
            // Ignore spaces
            else if (c == ' ') continue;
        }

        // Don't forget the last number
        if (num != 0)
            result += sign * num;

        return result;
    }
}