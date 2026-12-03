using System.Linq;

int[] containerIds = File.ReadAllLines("input.txt").Select(int.Parse).ToArray();

// Part 1 Solution

int top3Product = ProductOfIds(containerIds, 3, true);
Console.WriteLine(top3Product);

// Part 2 Solution

int bottom3Product = ProductOfIds(containerIds, 3, false);
Console.WriteLine(bottom3Product);


// ID Sorting function

int ProductOfIds(int[] ids, int numberOfIdsToSelect, bool mostCommon)
{

    var idCounts = new Dictionary<int, int>();

    // Build dictionary of ID frequencies
    foreach (int id in ids)
    {
        // If an ID isn't in the list yet, add it; if it is, increment its count
        if (!idCounts.ContainsKey(id))
        {
            idCounts.Add(id, 1);
        }
        else
        {
            idCounts[id]++;
        }
    }

    // Sort dictionary by highest or lowest count (depending on mostCommon) and select top/bottom numberOfIdsToSelect
    var sortedIds = mostCommon ? idCounts.OrderByDescending(id => id.Value).Take(numberOfIdsToSelect).ToArray() : idCounts.OrderBy(id => id.Value).Take(numberOfIdsToSelect).ToArray();

    // Multiply selected IDs together to get the final answer
    int topIdProduct = 1;
    foreach (var idCount in sortedIds)
    {
        topIdProduct *= idCount.Key;
    }

    return topIdProduct;
}