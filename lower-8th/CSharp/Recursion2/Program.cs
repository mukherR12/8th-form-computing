using System.Text.Json;
 
(int, int) DirectorySize(List<string> lines, int index, int total, List<int> sizes)
{
    if (index >= lines.Count || lines[index] == "$ cd ..")
    {
        sizes.Add(total);
        return (total, index + 1);
    }
    string[] parts = lines[index].Split(' ');
    if (parts[0] == "$" && parts[1] == "cd")
    {
        (int, int) sub = DirectorySize(lines, index + 1, 0, sizes);
        return DirectorySize(lines, sub.Item2, total + sub.Item1, sizes);
    }
    if (char.IsDigit(parts[0][0]))
    {
        return DirectorySize(lines, index + 1, total + int.Parse(parts[0]), sizes);
    }
    return DirectorySize(lines, index + 1, total, sizes);
}
 
int SumAtMost(List<int> sizes, int index, int limit)
{
    if (index >= sizes.Count)
    {
        return 0;
    }
    if (sizes[index] <= limit)
    {
        return sizes[index] + SumAtMost(sizes, index + 1, limit);
    }
    return SumAtMost(sizes, index + 1, limit);
}
 
int SmallestAtLeast(List<int> sizes, int index, int minimum)
{
    if (index >= sizes.Count)
    {
        return int.MaxValue;
    }
    int rest = SmallestAtLeast(sizes, index + 1, minimum);
    if (sizes[index] >= minimum && sizes[index] < rest)
    {
        return sizes[index];
    }
    return rest;
}
 
int NoSpaceLeftOnDevice1(List<string> lines)
{
    List<int> sizes = new List<int>();
    DirectorySize(lines, 1, 0, sizes);
    return SumAtMost(sizes, 0, 100000);
}
 
int NoSpaceLeftOnDevice2(List<string> lines)
{
    List<int> sizes = new List<int>();
    (int, int) root = DirectorySize(lines, 1, 0, sizes);
    int needed = root.Item1 - 40000000;
    return SmallestAtLeast(sizes, 0, needed);
}
 
bool HasRed(List<JsonElement> values, int index)
{
    if (index >= values.Count)
    {
        return false;
    }
    if (values[index].ValueKind == JsonValueKind.String && values[index].GetString() == "red")
    {
        return true;
    }
    return HasRed(values, index + 1);
}
 
int SumElements(List<JsonElement> elements, int index, bool ignoreRed)
{
    if (index >= elements.Count)
    {
        return 0;
    }
    return SumElement(elements[index], ignoreRed) + SumElements(elements, index + 1, ignoreRed);
}
 
int SumElement(JsonElement element, bool ignoreRed)
{
    if (element.ValueKind == JsonValueKind.Number)
    {
        return element.GetInt32();
    }
    if (element.ValueKind == JsonValueKind.Array)
    {
        return SumElements(element.EnumerateArray().ToList(), 0, ignoreRed);
    }
    if (element.ValueKind == JsonValueKind.Object)
    {
        List<JsonElement> values = element.EnumerateObject().Select(p => p.Value).ToList();
        if (ignoreRed && HasRed(values, 0))
        {
            return 0;
        }
        return SumElements(values, 0, ignoreRed);
    }
    return 0;
}
 
int JSAbacusFramework1(string input)
{
    using JsonDocument document = JsonDocument.Parse(input);
    return SumElement(document.RootElement, false);
}
 
int JSAbacusFramework2(string input)
{
    using JsonDocument document = JsonDocument.Parse(input);
    return SumElement(document.RootElement, true);
}
 
void AddEdge(Dictionary<string, List<string>> graph, string from, string to)
{
    if (!graph.ContainsKey(from))
    {
        graph[from] = new List<string>();
    }
    graph[from].Add(to);
}
 
void BuildGraph(List<string> lines, int index, Dictionary<string, List<string>> graph)
{
    if (index >= lines.Count)
    {
        return;
    }
    string[] parts = lines[index].Split('-');
    AddEdge(graph, parts[0], parts[1]);
    AddEdge(graph, parts[1], parts[0]);
    BuildGraph(lines, index + 1, graph);
}
 
int CountPathsFrom(Dictionary<string, List<string>> graph, List<string> neighbours, int index, List<string> visited, bool canRevisit)
{
    if (index >= neighbours.Count)
    {
        return 0;
    }
    return CountPaths(graph, neighbours[index], visited, canRevisit) + CountPathsFrom(graph, neighbours, index + 1, visited, canRevisit);
}
 
int CountPaths(Dictionary<string, List<string>> graph, string cave, List<string> visited, bool canRevisit)
{
    if (cave == "end")
    {
        return 1;
    }
    bool small = char.IsLower(cave[0]);
    if (small && visited.Contains(cave))
    {
        if (!canRevisit || cave == "start")
        {
            return 0;
        }
        return CountPathsFrom(graph, graph[cave], 0, visited, false);
    }
    List<string> next = new List<string>(visited);
    if (small)
    {
        next.Add(cave);
    }
    return CountPathsFrom(graph, graph[cave], 0, next, canRevisit);
}
 
int PassagePathing1(List<string> lines)
{
    Dictionary<string, List<string>> graph = new Dictionary<string, List<string>>();
    BuildGraph(lines, 0, graph);
    return CountPaths(graph, "start", new List<string>(), false);
}
 
int PassagePathing2(List<string> lines)
{
    Dictionary<string, List<string>> graph = new Dictionary<string, List<string>>();
    BuildGraph(lines, 0, graph);
    return CountPaths(graph, "start", new List<string>(), true);
}
 
List<string> noSpaceLines = File.ReadAllLines("AoC-Inputs/2022-day7.txt").ToList();
Console.WriteLine(NoSpaceLeftOnDevice1(noSpaceLines));
Console.WriteLine(NoSpaceLeftOnDevice2(noSpaceLines));
 
string abacusInput = File.ReadAllText("AoC-Inputs/2015-day12.txt");
Console.WriteLine(JSAbacusFramework1(abacusInput));
Console.WriteLine(JSAbacusFramework2(abacusInput));
 
List<string> passageLines = File.ReadAllLines("AoC-Inputs/2021-day12.txt").ToList();
Console.WriteLine(PassagePathing1(passageLines));
Console.WriteLine(PassagePathing2(passageLines));
 