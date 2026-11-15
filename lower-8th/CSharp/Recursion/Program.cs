UInt128 Fact(UInt128 n)
{
    if (n > 1)
    {
        return n * Fact(n - 1);
    }
    return 1;
}

List<int> FirstNaturalNumbers(int n)
{
    List<int> list;
    if (n == 0)
    {
        return new List<int>();
    }
    if (n <= 0)
    {
        list = FirstNaturalNumbers(n + 1);
    }
    else
    {
        list = FirstNaturalNumbers(n - 1);
    }
    
    list.Add(n);
    return list;

}

List<int> Split(int n)
{
    if (n.ToString().Length == 1)
    {
        return new List<int>() { n };
    }

    List<int> list = Split(int.Parse(n.ToString().Substring(0, n.ToString().Length - 1)));
    list.Add(int.Parse(n.ToString().Substring(n.ToString().Length - 1)));
    return list;
}

string PrettyPrintRecursive<T>(List<T> ls, int index)
{
    if (index == ls.Count - 1)
    {
        return ls[index].ToString();
    }
    return ls[index] + ", " + PrettyPrintRecursive(ls, index + 1);
}

string PrettyPrint<T>(List<T> ls)
{
    if (ls.Count <= 0)
    {
        return "\"{}\"";
    }
    return "\"{" + PrettyPrintRecursive(ls, 0) + "}\"";
}

bool IsPrimeRecursive(int num, int divisor)
{
    if (divisor > num/divisor)
    {
        return true;
    }
    if (num % divisor == 0)
    {
        return false;
    }
    return IsPrimeRecursive(num, divisor + 1);
}

bool IsPrime(int num)
{
    if (num < 2)
    {
        return false;
    }
    return IsPrimeRecursive(num, 2);
}

List<int> FibonacciIterative(int n)
{
    List<int> list = new List<int>();
    int a = 1;
    int b = 1;
    for (int i = 0; i < n; i++)
    {
        list.Add(a);
        int next = a + b;
        a = b;
        b = next;
    }
    return list;
}

List<int> FibonacciRecursive(int n)
{
    if (n <= 0)
    {
        return new List<int>();
    }
    if (n == 1)
    {
        return new List<int>() { 1 };
    }
    if (n == 2)
    {
        return new List<int>() { 1, 1 };
    }

    List<int> list = FibonacciRecursive(n - 1);
    list.Add(list[list.Count - 1] + list[list.Count - 2]);
    return list;
}

List<string> Permutations(string s)
{
    List<string> result = new List<string>();
    if (s.Length <= 1)
    {
        result.Add(s);
        return result;
    }

    for (int i = 0; i < s.Length; i++)
    {
        string rest = s.Substring(0, i) + s.Substring(i + 1);
        List<string> perms = Permutations(rest);
        for (int j = 0; j < perms.Count; j++)
        {
            result.Add(s[i] + perms[j]);
        }
    }
    return result;
}

bool IsPalindromicRecursive(string s, int left, int right)
{
    if (left >= right)
    {
        return true;
    }
    if (!char.IsLetterOrDigit(s[left]))
    {
        return IsPalindromicRecursive(s, left + 1, right);
    }
    if (!char.IsLetterOrDigit(s[right]))
    {
        return IsPalindromicRecursive(s, left, right - 1);
    }
    if (char.ToLower(s[left]) != char.ToLower(s[right]))
    {
        return false;
    }
    return IsPalindromicRecursive(s, left + 1, right - 1);
}

bool IsPalindromic(string s)
{
    return IsPalindromicRecursive(s, 0, s.Length - 1);
}

int GCD(int a, int b)
{
    if (b == 0)
    {
        return a;
    }
    return GCD(b, a % b);
}

void HanoiRecursive(List<int> counters, int n, int from, int to, int via)
{
    if (n == 0)
    {
        return;
    }
    HanoiRecursive(counters, n - 1, from, via, to);
    Console.WriteLine("move counter " + counters[n - 1] + " from peg " + from + " to peg " + to);
    HanoiRecursive(counters, n - 1, via, to, from);
}

void Hanoi(List<int> counters)
{
    HanoiRecursive(counters, counters.Count, 1, 3, 2);
}

Console.WriteLine(PrettyPrint(FirstNaturalNumbers(5)));
List<int> ls = new List<int>() {2, 5, 7};
Console.WriteLine(PrettyPrint(ls));
Console.WriteLine(IsPrime(17));

Console.WriteLine(PrettyPrint(FibonacciIterative(6)));
Console.WriteLine(PrettyPrint(FibonacciRecursive(6)));

List<string> perms = Permutations("abc");
Console.WriteLine(PrettyPrint(perms));
Console.WriteLine(IsPalindromic("A man, a plan, a canal, Panama!"));
Console.WriteLine(GCD(7, 0));
Hanoi(new List<int>() { 1, 2, 3 });