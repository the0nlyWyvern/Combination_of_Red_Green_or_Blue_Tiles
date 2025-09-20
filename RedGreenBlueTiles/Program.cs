namespace RedGreenBlueTiles
{
	public class Program
	{
		static void Main(String[] args)
		{
			CalRGBTiles(5);
			CalRGBTiles(10);
			CalRGBTiles(50);
		}

		static void CalRGBTiles(int blackTiles)
		{
			Solution s = new();
			long ans = s.FindTotalOfWays(blackTiles);

			Console.WriteLine($"For {blackTiles} tiles there are {ans} ways.");
		}
	}
}