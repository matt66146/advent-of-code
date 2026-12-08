var f = File.ReadAllLines("input.txt");
Dictionary<int, int> numCount = new Dictionary<int, int>();

foreach (var line in f)
{
    int num = int.Parse(line);
    if (numCount.ContainsKey(num))
    {
        numCount[num]++;
    }
    else
    {
        numCount[num] = 1;
    }
}

//part 1
var test = numCount.OrderByDescending(kp => kp.Value).Select(kp => kp.Key).Take(3).ToList();

double val = 1;

foreach (var item in test)
{
    val *= item;
}

Console.WriteLine("Part 1: ");
Console.WriteLine(val);

//part 2
test = numCount.OrderBy(kp => kp.Value).Select(kp => kp.Key).Take(3).ToList();

val = 1;

foreach (var item in test)
{
    val *= item;
}

Console.WriteLine("Part 2: ");
Console.WriteLine(val);
