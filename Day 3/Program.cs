string[] inputMap = File.ReadAllLines("input.txt");


int inputRows = inputMap.Length;
int inputColumns = inputMap[0].Length;

// Part 1 solution

List<(int, int)> inputTopLeftCorners = ValidTopLeftCorners(inputMap, inputRows, inputColumns);
Dictionary<(int, int), int> inputPotentialSquares = PotentialSquares(inputTopLeftCorners, inputRows, inputColumns);
int outputSquares = totalSquares(inputPotentialSquares, inputMap);
Console.WriteLine(outputSquares);


// Function for identifying valid top-left corners of squares
List<(int, int)> ValidTopLeftCorners(string[] forestMap, int rows, int columns)
{
    List<(int row, int column)> topLeftCorners = new();
    // Check which spaces are valid as possible top-left corners of squares (trees not at bottom or far-right)
    for (int r = 0; r < rows - 1; r++)
    {
        for (int c = 0; c < columns - 1; c++)
        {
            if (forestMap[r][c] == '#')
                topLeftCorners.Add((r, c));
        }
    }
    return topLeftCorners;
}

// Function for building potential squares for each valid top-left corner
Dictionary<(int, int), int> PotentialSquares(List<(int row, int column)> coords, int rows, int columns)
{
    Dictionary<(int row, int column), int> squares = new();

    // Check max possible square length and height from each possible starting coordinate, and add the smaller of the two as the max side length for that coordiate
    foreach ((int r, int c) in coords)
    {
        int maxLength = rows - r;
        int maxHeight = columns - c;

        squares.Add((r, c), Math.Min(maxHeight, maxLength));
    }

    return squares;
}

// Function for checking whether each potential square is valid and counting the total number of squares
int totalSquares(Dictionary<(int, int), int> possibleSquares, string[] forestMap)
{
    int squares = 0;

    // check squares of every possible side length from every possible top-left corner
    foreach (((int r, int c), int l) in possibleSquares)
    {
        // i starts at 1 because squares of side-length 1 (a single coordinate) do not counts
        for (int i = 1; i < l; i++)
        {
            // if all four corners of the potential square are trees, it is a valid square and the counter is incremented
            if (forestMap[r + i][c] == '#' && forestMap[r][c+i] == '#' && forestMap[r + i][c + i] == '#')
                squares++;
        }
    }

    return squares;
}