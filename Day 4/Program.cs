
// Part 1 solution

string[] inputBarcodes = File.ReadAllLines("input.txt");

int minTotalInstructions = 0;
foreach (string barcode in inputBarcodes)
{
    List<(char, int)> barcodePositions = BarcodeCharPositions(barcode);
    minTotalInstructions += MinimumInstructions(barcodePositions);
}
Console.WriteLine(minTotalInstructions);

// Part 2 solution

string megaBarcode = string.Concat(inputBarcodes);
List<(char, int)> megaBarcodeCharPositions = BarcodeCharPositions(megaBarcode);
int megaBarcodeInstructions = MinimumInstructions(megaBarcodeCharPositions);
Console.WriteLine(megaBarcodeInstructions);


// Make a list of which characters are featured in a barcode
List<(char, int)> BarcodeCharPositions(string barcode)
{
    List<(char letter, int index)> charPositions = new();

    // Check which indices in barcode are letters
    // Not a foreach because that would require using IndexOf which breaks if the barcode contains multiple of the same letter
    for (int i = 0; i < barcode.Length; i++)
    {
        if (barcode[i] != '?')
            charPositions.Add((barcode[i], i));
    }

    return charPositions;
}

// Find shortest string length that can produce the barcode
int MinimumInstructions(List<(char letter, int index)> charPositions)
{
    int uniqueChars = charPositions.Select(l => l.letter).Distinct().Count();

    // Barcodes with one unique letter or all ?s require just one instruction
    if (uniqueChars <= 1)
    {
        return 1;
    }

    // Loop bounds are the number of unique letters (shortest possible instruction set)
    // To highest index a letter appears in (longest possible instruction set)
    int upperBound = charPositions.Max(p => p.index) + 1;
    for (int i = uniqueChars; i <= upperBound; i++)
    {
        // Make a dictionary of letter and index to build instruction set of length i
        Dictionary<int, char> instructionSet = new();
        bool isValid = true;

        foreach ((char c, int n) in charPositions)
        {
            // Use modulo to check whether an instruction set of length i
            // Would place a letter where a different letter already exists
            // If it would, declare this length invalid and end the loop
            // If it would not, add the letter and index to the instruction set
            int patternIndex = n % i;
            if (instructionSet.TryGetValue(patternIndex, out char h))
            {
                if (h != c)
                {
                    isValid = false;
                    break;
                }
            }
            else
            {
                instructionSet.Add(patternIndex, c);
            }
        }
        // If instruction set of length i was never invalidated
        // Then i is the shortest possible length and can be returned without needing to check longer lengths
        if (isValid)
        {
            return i;
        }
    }
    // As a failsafe, return upperBound if all previous checks are invalidated
    return upperBound;
}