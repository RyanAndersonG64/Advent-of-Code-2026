string waypointInstructions = File.ReadAllText("input.txt").Trim();

// Part 1 solution

int distanceResult = distanceTraveled(waypointInstructions);
Console.WriteLine(distanceResult);


int distanceTraveled(string instructions)
{

    var colorValues = new Dictionary<char, int>
    {
        ['r'] = 1,
        ['o'] = 2,
        ['y'] = 3,
        ['g'] = 4,
        ['b'] = 5,
        ['v'] = 6,
    };

    int position = 0;
    int previousColorValue = 1;

    foreach (char c in instructions)
    {
        if (colorValues[c] > previousColorValue)
        {
            position += colorValues[c] - previousColorValue;
        }
        else
        {
            position += 6 - previousColorValue + colorValues[c];
        }

        previousColorValue = colorValues[c];
    }

    return position;
}