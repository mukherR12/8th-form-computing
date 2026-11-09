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

    List<int> list = Split(Int16.Parse(n.ToString().Substring(0, n.ToString().Length - 1)));
    list.Add(int.Parse(n.ToString().Substring(n.ToString().Length - 1)));
    return list;
}

Split(12345);
Console.WriteLine(Fact(10));