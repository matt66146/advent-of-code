using System.Security.Cryptography.X509Certificates;

var input = File.ReadAllLines("input.txt");
List<(long x, long y)> inputPoints = input.Select(line =>
   {
       var parts = line.Split(',');
       return (x: long.Parse(parts[0]), y: long.Parse(parts[1]));
   }).ToList();

//Draw.DrawTiles(inputPoints);
//Draw.DrawTiles(FindEdgePoints(inputPoints, 20));
//Part1(inputPoints);
Part2(inputPoints);


void Part1(List<(long x, long y)> inputPoints)
{
    long answer = 0;
    (long x, long y) bestA = (0, 0);
    (long x, long y) bestB = (0, 0);

    for (int y = 0; y < inputPoints.Count; y++)
    {
        for (int x = 1; x < inputPoints.Count; x++)
        {
            (long x, long y) a = (inputPoints[y].x, inputPoints[y].y);
            (long x, long y) b = (inputPoints[x].x, inputPoints[x].y);

            long area = (Math.Abs(a.x - b.x) + 1) * (Math.Abs(a.y - b.y) + 1);
            if (area > answer)
            {
                answer = area;
                bestA = a;
                bestB = b;
            }
            /*
            Console.WriteLine($"Point A: ({a.x}, {a.y}) | Point B: ({b.x}, {b.y}) | Area: {area}\n");
            Draw.DrawTiles(a, b);
            Console.WriteLine();
            */
        }
    }
    /*
    Console.WriteLine($"Best Area - Point A: ({bestA.x}, {bestA.y}) | Point B: ({bestB.x}, {bestB.y}) | Area: {answer}\n");
    Draw.DrawTiles(bestA, bestB);
    */
    Console.WriteLine($"Part 1 {answer}");

}

void Part2(List<(long x, long y)> inputPoints)
{
    long answer = 0;
    (long x, long y) bestA = (0, 0);
    (long x, long y) bestB = (0, 0);
    var edgePoints = FindEdgePoints2(inputPoints);
    Dictionary<long, (long minX, long maxX)> rowMap = new();

    foreach (var p in edgePoints)
    {
        if (!rowMap.TryGetValue(p.y, out var span))
        {
            rowMap[p.y] = (p.x, p.x);
        }
        else
        {
            long minX = span.minX < p.x ? span.minX : p.x;
            long maxX = span.maxX > p.x ? span.maxX : p.x;
            rowMap[p.y] = (minX, maxX);
        }
    }



    for (int y = 0; y < inputPoints.Count; y++)
    {
        Console.WriteLine(y);
        for (int x = 1; x < inputPoints.Count; x++)
        {
            (long x, long y) a = (inputPoints[y].x, inputPoints[y].y);
            (long x, long y) b = (inputPoints[x].x, inputPoints[x].y);

            long area = (Math.Abs(a.x - b.x) + 1) * (Math.Abs(a.y - b.y) + 1);
            var minX = Math.Min(a.x, b.x);
            var maxX = Math.Max(a.x, b.x);

            var minY = Math.Min(a.y, b.y);
            var maxY = Math.Max(a.y, b.y);

            bool validRect = PointInsideRect2(minX, maxX, minY, maxY, rowMap);



            if (area > answer && validRect)
            {

                answer = area;
                bestA = a;
                bestB = b;

            }
            /*
                        Console.WriteLine($"Point A: ({a.x}, {a.y}) | Point B: ({b.x}, {b.y}) | Area: {area}\n");
                        Draw.DrawTiles(a, b);
                        Console.WriteLine();
                        */

        }
    }
    /*
        Console.WriteLine($"Best Area - Point A: ({bestA.x}, {bestA.y}) | Point B: ({bestB.x}, {bestB.y}) | Area: {answer}\n");
        Draw.DrawTiles(bestA, bestB);
    */
    Console.WriteLine($"Part 2 {answer}");


}

bool PointInsideRect2(long minX, long maxX, long minY, long maxY,
                      Dictionary<long, (long minX, long maxX)> rowMap)
{
    // The rectangle is fully inside the polygon iff
    // for every row y between minY and maxY (inclusive),
    // the polygon's span on that row covers [minX, maxX].

    for (long y = minY; y <= maxY; y++)
    {
        if (!rowMap.TryGetValue(y, out var span))
            return false; // polygon doesn't exist on this row → outside

        // span must fully cover the rectangle horizontally
        if (span.minX > minX || span.maxX < maxX)
            return false;
    }

    return true; // all rows fully cover the rectangle
}


bool PointInsideRect(long minX, long maxX, long minY, long maxY, List<(long x, long y)> edgePoints)
{
    (long x, long y) topLeft = (minX, minY);
    (long x, long y) topRight = (maxX, minY);
    (long x, long y) bottomLeft = (minX, maxY);
    (long x, long y) bottomRight = (maxX, maxY);

    // --- Check Top Left ---
    var rowEdges = edgePoints.Where(e => e.y == topLeft.y).ToList();
    if (rowEdges.Count == 0)
        return false;

    long minRowX = rowEdges.Min(e => e.x);
    long maxRowX = rowEdges.Max(e => e.x);

    if (!(topLeft.x >= minRowX && topLeft.x <= maxRowX))
        return false;

    // --- Check Top Right ---
    rowEdges = edgePoints.Where(e => e.y == topRight.y).ToList();
    if (rowEdges.Count == 0)
        return false;

    minRowX = rowEdges.Min(e => e.x);
    maxRowX = rowEdges.Max(e => e.x);

    if (!(topRight.x >= minRowX && topRight.x <= maxRowX))
        return false;

    // --- Check Bottom Left ---
    rowEdges = edgePoints.Where(e => e.y == bottomLeft.y).ToList();
    if (rowEdges.Count == 0)
        return false;

    minRowX = rowEdges.Min(e => e.x);
    maxRowX = rowEdges.Max(e => e.x);

    if (!(bottomLeft.x >= minRowX && bottomLeft.x <= maxRowX))
        return false;

    // --- Check Bottom Right ---
    rowEdges = edgePoints.Where(e => e.y == bottomRight.y).ToList();
    if (rowEdges.Count == 0)
        return false;

    minRowX = rowEdges.Min(e => e.x);
    maxRowX = rowEdges.Max(e => e.x);

    if (!(bottomRight.x >= minRowX && bottomRight.x <= maxRowX))
        return false;

    // All corners passed
    return true;
}

List<(long x, long y)> FindEdgePoints2(List<(long x, long y)> inputPoints)
{
    List<(long x, long y)> edgePoints = new();

    for (int i = 0; i < inputPoints.Count; i++)
    {
        var a = inputPoints[i];
        var b = inputPoints[(i + 1) % inputPoints.Count];

        // Horizontal edge
        if (a.y == b.y)
        {
            long y = a.y;
            long minX = Math.Min(a.x, b.x);
            long maxX = Math.Max(a.x, b.x);

            for (long x = minX; x <= maxX; x++)
                edgePoints.Add((x, y));
        }

        // Vertical edge
        else if (a.x == b.x)
        {
            long x = a.x;
            long minY = Math.Min(a.y, b.y);
            long maxY = Math.Max(a.y, b.y);

            for (long y = minY; y <= maxY; y++)
                edgePoints.Add((x, y));
        }
    }

    return edgePoints;
}

List<(long x, long y)> FindEdgePoints(List<(long x, long y)> inputPoints, int gridSize)
{
    List<(long x, long y)> edgePoints = [.. inputPoints];
    for (int y = 0; y < gridSize; y++)
    {
        Console.WriteLine(y);

        for (int x = 0; x < gridSize; x++)
        {
            (long x, long y) point = (x, y);
            if (PointOnEdge(point, inputPoints))
            {
                edgePoints.Add(point);
            }
        }
    }
    return edgePoints;
}

bool PointOnEdge((long x, long y) p, List<(long x, long y)> inputPoints)
{
    for (int i = 0; i < inputPoints.Count; i++)
    {
        var a = inputPoints[i];
        var b = inputPoints[(i + 1) % inputPoints.Count];

        //Horizontal
        if (a.y == b.y && a.y == p.y)
        {
            long y = a.y;
            long minX = Math.Min(a.x, b.x);
            long maxX = Math.Max(a.x, b.x);

            if (p.x >= minX && p.x <= maxX)
            {
                return true;
            }
        }

        //Vertical
        if (a.x == b.x && a.x == p.x)
        {
            long x = a.x;
            long minY = Math.Min(a.y, b.y);
            long maxY = Math.Max(a.y, b.y);

            if (p.y >= minY && p.y <= maxY)
                return true;
        }
    }

    return false;
}

public class Draw
{
    public static void DrawTiles(List<(long x, long y)> inputPoints)
    {
        int gridSize = 20;
        bool[,] grid = new bool[gridSize, gridSize];
        foreach (var point in inputPoints)
        {
            grid[point.x, point.y] = true;
        }

        for (int y = 0; y < gridSize; y++)
        {
            for (int x = 0; x < gridSize; x++)
            {
                if (grid[x, y])
                {
                    Console.Write('#');
                }
                else
                {
                    Console.Write('.');
                }
            }
            Console.WriteLine("");
        }
        Console.WriteLine("");
    }

    public static void DrawTiles((long x, long y) pointA, (long x, long y) pointB)
    {
        int gridSize = 20;
        bool[,] grid = new bool[gridSize, gridSize];

        // Find the bounds of the rectangle
        long minX = Math.Min(pointA.x, pointB.x);
        long maxX = Math.Max(pointA.x, pointB.x);
        long minY = Math.Min(pointA.y, pointB.y);
        long maxY = Math.Max(pointA.y, pointB.y);

        // Mark all cells within the rectangle
        for (long y = minY; y <= maxY; y++)
        {
            for (long x = minX; x <= maxX; x++)
            {
                grid[x, y] = true;
            }
        }

        for (int y = 0; y < gridSize; y++)
        {
            for (int x = 0; x < gridSize; x++)
            {
                if (grid[x, y])
                {
                    Console.Write('#');
                }
                else
                {
                    Console.Write('.');
                }
            }
            Console.WriteLine();
        }
    }
}
