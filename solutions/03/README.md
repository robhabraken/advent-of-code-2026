# Solutions to Day 3: Foggy Forest

*For the puzzle description, see [Advent of Code 2026 - Day 3](https://adventofcode.com/2026/day/3).*

Here are my solutions to the puzzles of today. Written chronologically so you can follow both my code and line of thought.

## Part 1

This almost was a first time right for me, hadn't I read it wrong... I initially counted all rectangles, not only the squares. But that's even easier, using the same base principles:
- I loop through the entire grid once from top left to bottom right (minus -1,-1 because the last row and column can never be the starting point of a square looking down and to the right), and for each `#` I find I will start looking for a square. You can see this as flagging a potential top left corner of a square. Let's say this is at `x,y`.
- From that position, I only walk down on the same column (fixed x-position). Every `#` I find there could be the left bottom corner of a square. The distance between those y-positions determines the size of the square. Let's name that point `x,y1`.
- Now we know, since it's a square, that the other corners should be the same distance on the x-axis from those points as well. If this distance is `dY = y1 - y` then the x-position of the right side of the square is `x1 = x + dY`. So I simply check if `x1,y` and `x1,y1` are within the boundaries of the grid, and contain a tree (`#`).

Effectively, this is only 7 lines of code with 3 loops and 3 if-statements.

## Part 2

While this looks challenging, the approach is almost the same, only we need to find the delta on both the x-axis and the y-axis. Let's take this example to explain: 

```
....#..
.......
#......
.......
......#
.......
..#....
```
Same start, I'm looping over the grid to find any `#` and treat it as a top left corner. That will be at `y,x = 0,4` (I always put the y-axis first in looping because that's looping from top to bottom through the file in terms of lines).

Now, from that position onwards, I am going to do one inner loop that starts at `y,x + 1`. And I'm only increasing both the `x` and `y` coordinates so again I'm only looking towards the right and towards the bottom. But now I'm not going over one axis, but over both.

This will find me (in this case) only the tree at `y,x = 4,6`. That will be my top right corner of the square (potentially). I only have to discover square in one direction / orientation to find all of them. And this also gives me the delta's: `dY = 4 - 0 = 4` and `dX = 6 - 4 = 2`.

The trick here is, if we need to travel 2 to the right and 4 down for the first corner, the next corner is 2 down and 4 right (because the 90 degree angle, the coordinates flip). Meaning the third corner of the square should be at `x1 = x - dY` and `y1 = y + dX`. That's right, the y-position again increases, and the x-position decreases so we need to substract that: y plus delta x, and x  minus delta y. And we can do that both for the top left and the top right corner of the square, because it's a square, meaning that the relative position from the top left and bottom left corner are equal to that of the top right and bottom right corner.

We now can do the same as with part 1: check if we see a tree at those calculated positions. Same principle, find one corner, find the next, calculate the distance, and calculate the coordinates of the expected two other corners and verify.

### Listing the trees first - from 40 ms to 23 ms

I've updated my solution to improve the performance quite a bit: it now only takes less than 23 ms instead of 40 ms. In my initial solution, I looped over all tiles to the bottom right of my current position to find trees that could potentially be the top right corner of a square. But there are a lot of empty tiles as well (ground), and this way I'm inspecting the same tile once for every other tile, so there's a lot of redundancy. So I came up with the idea to start with looping over the entire grid once, and building up a tuple `List<(int y, int x)>()` of all the locations of trees. Now, I can retrieve a list of trees to my lower right by just querying this list for each tile on the grid. And I don't have to loop over the grid anymore, just over the tree locations. It's even less code and also more elegant, apart from being almost twice as fast.

### Dropping LINQ - from 23 to under 7 ms

The tree list was a great idea, but the LINQ query quite expensive now, so I switched back to a next for-loop over that same tree list, and added `x1 > x1` to the if-statement to replace the where-condition of the LINQ query. Due to the list being sorted I don't have to check for the `y` coordinate because I will start at the next tree by starting the inner loop at `j = i + 1` and that will never be 'above' me in the grid.

Also, I moved out the `input.Length` and `input[0].Length` calls and declared a variable for them, which saved multiple reads of that value in the inner loop.

Both changes increased the LoC a bit and my solution doesn't look as clean and elegant as the previous version, but I think this 3x speedup is a worth a little extra code.