using RedGreenBlueTiles;

namespace RedGreenBlueTilesTest
{
	[TestFixture]
	public class SolutionTest
	{
		const int r = 2; // length of red tile = 2
		const int g = 3; // length of green tile = 3;
		const int b = 4; // length of blue tile = 4;

		Solution s = new();

		[Test]
		public void FindNumOfWaysForOneColor_red15_986()
		{
			// Arrange
			const int colorLength = r; //red
			int blackTiles = 15;
			long expected = 986;

			// Act+ Assert
			Assert.That(s.FindNumOfWaysForOneColor(blackTiles, colorLength),
				Is.EqualTo(expected));
		}

		[Test]
		public void FindNumOfWaysForOneColor_green15_188()
		{
			// Arrange
			const int colorLength = g; // green
			int blackTiles = 15;
			long expected = 188;

			// Act+ Assert
			Assert.That(s.FindNumOfWaysForOneColor(blackTiles, colorLength),
				Is.EqualTo(expected));
		}

		[Test]
		public void FindNumOfWaysForOneColor_blue15_68()
		{
			// Arrange
			const int colorLength = b;
			int blackTiles = 15;
			long expected = 68;

			// Act+ Assert
			Assert.That(s.FindNumOfWaysForOneColor(blackTiles, colorLength),
				Is.EqualTo(expected));
		}

		[Test]
		public void FindNumOfWaysForOneColor_red20_10945()
		{
			// Arrange
			const int colorLength = r;
			int blackTiles = 20;
			long expected = 10945;

			// Act+ Assert
			Assert.That(s.FindNumOfWaysForOneColor(blackTiles, colorLength),
				Is.EqualTo(expected));
		}

		[Test]
		public void FindNumOfWaysForOneColor_green20_1277()
		{
			// Arrange
			const int colorLength = g;
			int blackTiles = 20;
			long expected = 1277;

			// Act+ Assert
			Assert.That(s.FindNumOfWaysForOneColor(blackTiles, colorLength),
				Is.EqualTo(expected));
		}

		[Test]
		public void FindNumOfWaysForOneColor_blue20_344()
		{
			// Arrange
			const int colorLength = b;
			int blackTiles = 20;
			long expected = 344;

			// Act+ Assert
			Assert.That(s.FindNumOfWaysForOneColor(blackTiles, colorLength),
				Is.EqualTo(expected));
		}

		// ---

		[Test]
		public void FindTotalOfWays_5_12()
		{
			// Arrange
			int blackTiles = 5;
			long expected = 12;

			// Act + Assert
			Assert.That(s.FindTotalOfWays(blackTiles), Is.EqualTo(expected));
		}

		[Test]
		public void FindTotalOfWays_10_128()
		{
			// Arrange
			int blackTiles = 10;
			long expected = 128;

			// Act + Assert
			Assert.That(s.FindTotalOfWays(blackTiles), Is.EqualTo(expected));
		}


		[Test]
		public void FindTotalOfWays_2_1()
		{
			// Arrange
			int blackTiles = 2;
			long expected = 1;

			/// Act + Assert
			Assert.That(s.FindTotalOfWays(blackTiles), Is.EqualTo(expected));
		}

		[Test]
		public void FindTotalOfWays_15_1242()
		{
			// Arrange
			int blackTiles = 15;
			long expected = 1242;

			// Act + Assert
			Assert.That(s.FindTotalOfWays(blackTiles), Is.EqualTo(expected));
		}

		[Test]
		public void FindTotalOfWays_20_12566()
		{
			// Arrange
			int blackTiles = 20;
			long expected = 12566;

			// Act + Assert
			Assert.That(s.FindTotalOfWays(blackTiles), Is.EqualTo(expected));
		}

		[Test]
		public void FindTotalOfWays_30_1413348()
		{
			// Arrange
			int blackTiles = 30;
			long expected = 1413348;

			/// Act + Assert
			Assert.That(s.FindTotalOfWays(blackTiles), Is.EqualTo(expected));
		}

		[Test]
		public void FindTotalOfWays_40_168468388()
		{
			// Arrange
			int blackTiles = 40;
			long expected = 168468388;

			// Act + Assert
			Assert.That(s.FindTotalOfWays(blackTiles), Is.EqualTo(expected));
		}
	}
}