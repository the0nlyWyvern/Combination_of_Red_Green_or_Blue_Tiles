namespace RedGreenBlueTiles
{
	public class Solution
	{
		public long FindTotalOfWays(int numTiles)
		{
			const int r = 2; // length of red tile = 2
			const int g = 3; // length of green tile = 3;
			const int b = 4; // length of blue tile = 4;

			long ans = 0;

			ans += FindNumOfWaysForOneColor(numTiles, r);
			ans += FindNumOfWaysForOneColor(numTiles, g);
			ans += FindNumOfWaysForOneColor(numTiles, b);

			return ans;
		}

		public long FindNumOfWaysForOneColor(int numTiles, int colorLength)
		{
			long ans = 0;

			int a = numTiles - colorLength + 1;
			int b = 1;

			while (a >= b)
			{
				ans += Combination(a, b);
				a -= colorLength - 1;
				b++;
			}
			return ans;
		}

		private long Combination(int n, int r)
		{
			if (n < r)
			{
				throw new ArgumentException("Invalid input: n must >= r");
			}

			r = Math.Min(r, n - r);

			long ans = 1;

			for (int i = 1; i <= r; i++)
			{
				ans *= n;
				ans /= i;
				n--;
			}
			return ans;
		}
	}
}
