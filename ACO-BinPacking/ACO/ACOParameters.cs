namespace ACO_BinPacking.ACO;

public class ACOParameters
{
	public int AntCount { get; set; } = 20;
	public int Iterations { get; set; } = 100;
	public double Alpha { get; set; } = 1.0;
	public double Beta { get; set; } = 2.0;
	public double Rho { get; set; } = 0.1;
}
