#include <algorithm>
#include <iostream>
#include <stdexcept>

using namespace std;

void CalRGBTiles(int);

int main() {
    CalRGBTiles(5);
    CalRGBTiles(10);
    CalRGBTiles(50);

    return 0;
}

//---

long Combination(int n, int r) {
    if (n < r) {
        throw invalid_argument("Invalid input: n must >= r");
    }

    r = min(r, n - r);
    long ans = 1;

    for (int i = 1; i <= r; i++) {
        ans *= n;
        ans /= i;
        n--;
    }
    return ans;
}

long FindNumOfWaysForOneColor(int numTiles, int colorLength) {
    long ans = 0;

    int a = numTiles - colorLength + 1;
    int b = 1;

    while (a >= b) {
        ans += Combination(a, b);
        a -= colorLength - 1;
        b++;
    }

    return ans;
}

long FindTotalOfWays(int numTiles) {
    const int r = 2;  // length of red tile
    const int g = 3;  // length of green tile
    const int b = 4;  // length of blue tile

    long ans = 0;

    ans += FindNumOfWaysForOneColor(numTiles, r);
    ans += FindNumOfWaysForOneColor(numTiles, g);
    ans += FindNumOfWaysForOneColor(numTiles, b);

    return ans;
}

void CalRGBTiles(int blackTiles) {
    cout << "For " << blackTiles << " tiles there are "
         << FindTotalOfWays(blackTiles) << " ways.\n";
}
