string[] lines = File.ReadAllLines("input.txt");
int size = lines.Length;
bool[,] grid = new bool[size, size];
int numSquares = 0;

for (int r = 0; r < size; r++)
{
    string line = lines[r];
    for (int c = 0; c < size; c++)
    {
        grid[r, c] = line[c] == '#';
    }
}

int rows = grid.GetLength(0);
int cols = grid.GetLength(1);
Part1();
Part2();

void Part2()
{
    numSquares = 0;
    for (int r = 0; r < rows; r++)
    {
        for (int c = 0; c < cols; c++)
        {
            bool hasTree = grid[r, c];

            if (hasTree)
            {

                int dr = 0;
                int dc = 1;
                while (dr <= c)
                {

                }
            }
        }

        Console.WriteLine($"Part2 - Number of squares: {numSquares}");
    }

    void Part1()
    {
        numSquares = 0;
        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < cols; c++)
            {
                bool hasTree = grid[r, c];

                if (hasTree)
                {
                    int distance = 1;
                    while (r + distance < rows && c + distance < cols)
                    {
                        if (grid[r + distance, c])
                        {
                            if (grid[r, c + distance])
                            {
                                if (grid[r + distance, c + distance])
                                {
                                    numSquares++;
                                }
                            }
                        }
                        distance++;
                    }
                }
            }
        }

        Console.WriteLine($"Part1 - Number of squares: {numSquares}");
    }
