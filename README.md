# Red, Green, or Blue Tiles - Application of Combination

<img src="./docs/images/image.png" alt="Green blocks" width="100%">

## Problem

A row of five black square tiles is to have a number of its tiles replaced with colored oblong tiles chosen from **red** (length two), **green** (length three), or **blue** (length four).

If red tiles are chosen there are exactly seven ways this can be done.

<img src="./docs/images/RedTiles.png" alt="Red blocks" width="300px">

If green tiles are chosen there are three ways.

<img src="./docs/images/GreenTiles.png" alt="Green blocks" width="300px">

And if blue tiles are chosen there are two ways.

<img src="./docs/images/BlueTiles.png" alt="Blue blocks" width="300px">

Assuming that colors cannot be mixed there are
_7 + 3 + 2 = 12 ways_ of replacing the black tiles in a row measuring five units in length.

If there were 10 black tiles, there are 128 ways of replacing the black tiles.

How many different ways can the black tiles in a row measuring fifty units in length be replaced if colors cannot be mixed and at least one colored tile must be used?

## Usage

You can start with C# solution (test cases included).
Or standalone, solution-only C++ file in "./docs/cppSourceCode/main.cpp"

## References

From [Project Euler - Problem 116](https://projecteuler.net/problem=116 "Project Euler")
