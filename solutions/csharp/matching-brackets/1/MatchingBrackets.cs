using System.Collections.Generic;

public static class MatchingBrackets
{
    public static bool IsPaired(string input)
    {
        var expected = new Stack<char>();  // закривальні дужки, які ще чекаємо

        foreach (char c in input)
        {
            switch (c)
            {
                case '(':
                    expected.Push(')');
                    break;
                case '[':
                    expected.Push(']');
                    break;
                case '{':
                    expected.Push('}');
                    break;
                case ')':
                case ']':
                case '}':
                    if (expected.Count == 0 || expected.Pop() != c)
                        return false;
                    break;
            }
        }

        return expected.Count == 0;
    }
}