string[] inputMap = File.ReadAllLines("input.txt");


int inputRows = inputMap.Length;
int inputColumns = inputMap[0].Length;

//
// Part 1 solution
// 

List<(int, int)> inputTopLeftCorners = ValidTopLeftCorners(inputMap, inputRows, inputColumns);
Dictionary<(int, int), int> inputPotentialSquares = PotentialSquares(inputTopLeftCorners, inputRows, inputColumns);
int outputSquares = TotalSquares(inputPotentialSquares, inputMap);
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

// Function for checking whether each potential square is valid (trees at every corner) and counting the total number of squares
int TotalSquares(Dictionary<(int, int), int> possibleSquares, string[] forestMap)
{
    int squares = 0;

    // check squares of every possible side length from every possible top-left corner
    foreach (((int r, int c), int l) in possibleSquares)
    {
        // i starts at 1 because squares of side-length 1 (a single coordinate) do not counts
        for (int i = 1; i < l; i++)
        {
            // if all four corners of the potential square are trees, it is a valid square and the counter is incremented
            if (forestMap[r + i][c] == '#' && forestMap[r][c + i] == '#' && forestMap[r + i][c + i] == '#')
                squares++;
        }
    }

    return squares;
}

//
// Part 2 solution
//

List<(int, int)> inputTopmostCorners = ValidTopmostCornersForRotatedSquares(inputMap, inputRows, inputColumns);
Dictionary<(int, int), (int, int)> inputPotentialRotatedSquares = PotentialRotatedSquares(inputTopmostCorners, inputRows, inputColumns);
int outputRotatedSquares = TotalRotatedSquares(inputPotentialRotatedSquares, inputMap);
Console.WriteLine(outputSquares + outputRotatedSquares);

// Function for identifying topmost corners of rotated squares
List<(int, int)> ValidTopmostCornersForRotatedSquares(string[] forestMap, int rows, int columns)
{
    List<(int row, int column)> topmostCorners = new();

    // Check which spaces are valid topmost corners for rotated squares
    // Can be any column, but not the bottom or second-from-bottom row due to how the rotated squares work
    for (int r = 0; r < rows - 2; r++)
    {
        for (int c = 1; c < columns - 1; c++)
        {
            if (forestMap[r][c] == '#')
                topmostCorners.Add((r, c));
        }
    }
    return topmostCorners;
}

// Function for building potential rotated squares from each topmost corner
Dictionary<(int, int), (int, int)> PotentialRotatedSquares(List<(int row, int column)> coords, int rows, int columns)
{
    Dictionary<(int, int), (int, int)> potentialRotatedSquares = new();

    // Max left and right displacement are the topmost corner's distance from left and right edges
    // Max horizontal displacement takes the Max rather than the Min because nothing is known
        // about the topmost corner's horizontal position relative to the other corners
    // Max vertical displacement is half the distance from the bottom, since the topmost corner will always have all three other corners be below it
    foreach ((int r, int c) in coords)
    {
        int maxDisplacement1 = columns - c - 1;
        int maxDisplacement2 = c;

        potentialRotatedSquares.Add((r, c), (maxDisplacement1, maxDisplacement2));
    }
    return potentialRotatedSquares;
}

// Checks if a space's coordinates are in the forest and are a tree
// Needed for TotelRotatedSSquares because maxHorizontalDisplacement can potentially leave the forest
bool IsTree(string[] forestMap, int row, int column)
{
    if (row >= 0 && row < forestMap.Length && column >= 0 && column < forestMap[0].Length)
    {
        if (forestMap[row][column] == '#')
        {
            return true;
        }
    }
    return false;
}

// Function for checking which potential rotated squares are valid and counting the total number of valid ones
int TotalRotatedSquares(Dictionary<(int, int), (int, int)> rotatedSquareCandidates, string[] forestMap)
{
    int squares = 0;

    foreach(((int r, int c), (int d1, int d2)) in rotatedSquareCandidates)
    {
        for (int x = 1; x <= d1; x++)
        {
            for (int y = 1; y <= d2; y++)
            {
                if (IsTree(forestMap, r + y, c + x) && IsTree(forestMap, r + y + x, c + x - y) && IsTree(forestMap, r + x, c - y))
                    squares++;
            }
        }
    }

    return squares;
}