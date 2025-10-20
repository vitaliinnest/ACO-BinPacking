using ACO_BinPacking.ACO;
using ACO_BinPacking.Models;

var items = new List<Item>
{
	new("a", 7),
	new("b", 5),
	new("c", 4),
	new("d", 3)
};

double capacity = 10;
var parameters = new ACOParameters { AntCount = 10, Iterations = 30 };
var aco = new ACOAlgorithm(items, capacity, parameters);
var best = aco.Run();

Console.WriteLine("\nBest solution:");
int binIndex = 1;

foreach (var bin in best)
{
	Console.WriteLine($"Bin {binIndex++}: {string.Join(", ", bin.Items.Select(i => i.Name))}");
}
