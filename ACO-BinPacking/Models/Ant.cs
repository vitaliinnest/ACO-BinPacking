namespace ACO_BinPacking.Models;

public class Ant
{
	public List<Bin> Bins { get; private set; } = [];
	public double Fitness => Bins.Count;

	public void ConstructSolution(List<Item> items, double capacity)
	{
		Bins.Clear();
		Bins.Add(new Bin(capacity));

		foreach (var item in items)
		{
			bool placed = false;

			foreach (var bin in Bins)
			{
				if (bin.TryAdd(item))
				{
					placed = true;
					break;
				}
			}

			if (!placed)
			{
				var newBin = new Bin(capacity);
				newBin.TryAdd(item);
				Bins.Add(newBin);
			}
		}
	}
}
