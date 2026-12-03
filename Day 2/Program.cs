using System.Text;

string waypointInstructions = File.ReadAllText("input.txt").Trim();

// Part 1 solution

int distanceResult = distanceTraveled(waypointInstructions);
Console.WriteLine(distanceResult);

// Part 2 solution

string rearrangedWaypointInstructions = rearrangeInstructions(waypointInstructions);
int rearrangedDistance = distanceTraveled(rearrangedWaypointInstructions);
Console.WriteLine(rearrangedDistance);

// Distance traveled function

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
        // Add distance traveled each step
        if (colorValues[c] > previousColorValue)
        {
            position += colorValues[c] - previousColorValue;
        }
        else
        {
            position += 6 - previousColorValue + colorValues[c];
        }

        // Store value of c for comparison with next step
        previousColorValue = colorValues[c];
    }

    return position;
}

// Instruction rearranging function

string rearrangeInstructions(string instructions)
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

    StringBuilder rearrangedInstructions = new StringBuilder();

    StringBuilder redString = new StringBuilder();
    StringBuilder violetString = new StringBuilder();
    StringBuilder blueString = new StringBuilder();
    StringBuilder greenString = new StringBuilder();
    StringBuilder yellowString = new StringBuilder();
    StringBuilder orangeString = new StringBuilder();

    foreach (char c in instructions)
    {
        switch (c)
        {
            case 'r':
                redString.Append(c);
                break;
            case 'v':
                violetString.Append(c);
                break;
            case 'b':
                blueString.Append(c);
                break;
            case 'g':
                greenString.Append(c);
                break;
            case 'y':
                yellowString.Append(c);
                break;
            default:
                orangeString.Append(c);
                break;
        }
    }

    rearrangedInstructions.Append(redString.ToString());
    rearrangedInstructions.Append(violetString.ToString());
    rearrangedInstructions.Append(blueString.ToString());
    rearrangedInstructions.Append(greenString.ToString());
    rearrangedInstructions.Append(yellowString.ToString());
    rearrangedInstructions.Append(orangeString.ToString());

    return rearrangedInstructions.ToString();

}