namespace ACO_BinPacking.Models;

public class Bin(double capacity)
{
	public double Capacity { get; } = capacity;
	public double Remaining { get; private set; } = capacity;
	public List<Item> Items { get; } = [];

	public bool TryAdd(Item item)
	{
		if (item.Weight <= Remaining)
		{
			Items.Add(item);
			Remaining -= item.Weight;
			return true;
		}
		return false;
	}
}
