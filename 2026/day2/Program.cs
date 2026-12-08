//Part1();
Part2();
Part2Math();

void Part2Math()
{
    List<char> instructions = File.ReadAllText("input.txt").Trim().ToCharArray().ToList();

    List<char> data = ['r', 'o', 'y', 'g', 'b', 'v'];
    double distance = (data.Count - 1) * (data.Count - 1) + (data.Count * (instructions.Count - (data.Count - 1)));
    Console.WriteLine($"Part 2 Math (requires 1 of each letter): {distance}");
}
void Part2()
{
    List<char> instructions = File.ReadAllText("input.txt").Trim().ToCharArray().ToList();
    List<char> data = ['r', 'o', 'y', 'g', 'b', 'v'];
    Dictionary<char, NodeInfo> nodeInfo = new Dictionary<char, NodeInfo>();

    for (int i = 0; i < data.Count; i++)
    {
        nodeInfo[data[i]] = new NodeInfo(i, 0);
    }

    foreach (var instruction in instructions)
    {
        nodeInfo[instruction].Count++;
    }
    double distance = 0;
    char currentLetter = 'r';
    int total = instructions.Count;
    while (total > 0)
    {
        var currentNode = nodeInfo[currentLetter];
        //Same letter case
        if (currentNode.Count > 0)
        {
            distance += data.Count * currentNode.Count;
            total -= currentNode.Count;
            currentNode.Count = 0;
        }
        else
        {
            bool foundNext = false;
            int travel = 1;
            while (!foundNext)
            {
                var nextNode = data[(((currentNode.Index - travel) + data.Count) % data.Count)];
                if (nodeInfo[nextNode].Count > 0)
                {
                    foundNext = true;
                    currentLetter = nextNode;
                    distance += (nodeInfo[currentLetter].Index - currentNode.Index + data.Count) % data.Count;
                    nodeInfo[currentLetter].Count--;
                    total--;
                }
                else
                {
                    travel++;
                }
            }
        }
    }
    Console.WriteLine($"Part 2: {distance}");
}
void Part1()
{
    List<char> instructions = File.ReadAllText("input.txt").ToCharArray().ToList();

    List<char> data = ['r', 'o', 'y', 'g', 'b', 'v'];
    int currentIndex = 0;
    int totalDistance = 0;
    for (int i = 0; i < instructions.Count; i++)
    {
        var currentInstruction = instructions[i];
        int j = currentIndex + 1;
        if (j >= data.Count)
        {
            j = 0; // Wrap around to the beginning of the list
        }
        while (true)
        {
            totalDistance++;
            if (data[j] == currentInstruction)
            {
                currentIndex = j; // Move to the next index for the next search
                break; // Exit the inner loop once the instruction is found
            }
            j++;
            if (j >= data.Count)
            {
                j = 0; // Wrap around to the beginning of the list
            }
        }
    }
    Console.WriteLine($"Part 1: {totalDistance}");
}

public class NodeInfo(int index, int count)
{
    public int Index { get; set; } = index;
    public int Count { get; set; } = count;
}
