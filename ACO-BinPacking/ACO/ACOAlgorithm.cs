using ACO_BinPacking.Models;

namespace ACO_BinPacking.ACO;

public class ACOAlgorithm
{
	private readonly ACOParameters _params;
	private readonly List<Item> _items;
	private readonly double _capacity;
	private readonly double[,] _pheromone;

	public ACOAlgorithm(List<Item> items, double capacity, ACOParameters parameters)
	{
		_items = items;
		_capacity = capacity;
		_params = parameters;
		_pheromone = new double[items.Count, items.Count];

		for (int i = 0; i < items.Count; i++)
		{
			for (int j = 0; j < items.Count; j++)
			{
				_pheromone[i, j] = 1.0;
			}
		}
	}

	public List<Bin> Run()
	{
		List<Bin> bestSolution = null!;
		double bestFitness = double.MaxValue;

		for (int it = 0; it < _params.Iterations; it++)
		{
			var ants = new List<Ant>();
			for (int k = 0; k < _params.AntCount; k++)
			{
				var ant = new Ant();
				// вибір порядку предметів за феромоном
				var order = BuildOrder();
				ant.ConstructSolution(order, _capacity);
				ants.Add(ant);
			}

			// Оновлення феромону
			UpdatePheromone(ants);

			var bestAnt = ants.OrderBy(a => a.Fitness).First();
			if (bestAnt.Fitness < bestFitness)
			{
				bestFitness = bestAnt.Fitness;
				bestSolution = bestAnt.Bins;
			}

			Console.WriteLine($"Iteration {it + 1}: {bestFitness} bins");
		}

		return bestSolution;
	}

	private List<Item> BuildOrder()
	{
		return _items.OrderBy(_ => Guid.NewGuid()).ToList();
	}

	private void UpdatePheromone(List<Ant> ants)
	{
		for (int i = 0; i < _items.Count; i++)
		{
			for (int j = 0; j < _items.Count; j++)
			{
				_pheromone[i, j] *= (1 - _params.Rho);
			}
		}

		foreach (var ant in ants.OrderBy(a => a.Fitness).Take(3))
		{
			var order = _items;
			for (int i = 0; i < order.Count - 1; i++)
			{
				_pheromone[i, i + 1] += 1.0 / ant.Fitness;
			}
		}
	}
}
