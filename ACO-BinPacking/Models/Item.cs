namespace ACO_BinPacking.Models;

public class Item(string name, double weight)
{
	public string Name { get; set; } = name;
	public double Weight { get; set; } = weight;
}
