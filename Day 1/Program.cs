using System.Linq;

int[] containerIds = File.ReadAllLines("input.txt").Select(int.Parse).ToArray();
int product = productOfMostCommonIds(containerIds, 3);
Console.WriteLine(product);

int productOfMostCommonIds(int[] ids, int numberOfTopIds)
{

    var idCounts = new Dictionary<int, int>();

    foreach (int id in ids)
    {
        if (!idCounts.ContainsKey(id))
        {
            idCounts.Add(id, 1);
        }
        else
        {
            idCounts[id]++;
        }
    }

    var topIds = idCounts.OrderByDescending(id => id.Value).Take(numberOfTopIds).ToArray();
    int topIdProduct = 1;
    foreach (var idCount in topIds)
    {
        topIdProduct *= idCount.Key;
    }

    return topIdProduct;
}

