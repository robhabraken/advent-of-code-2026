# Solutions to Day 7: Lava Flows

*For the puzzle description, see [Advent of Code 2026 - Day 7](https://adventofcode.com/2026/day/7).*

Here are my solutions to the puzzles of today. Written chronologically so you can follow both my code and line of thought.

## Part 1

For the first part I built a simple solver using a `Location` class that stores the original instructions (and parses them), the coordinates and a boolean to indicate if I know the coordinates of this location yet. Then I start looping over all locations and derive coordinates from those:
- when a location lies in between two other locations and I know the `x,y` values of those other two, I can set the its coordinates;
- when a value is positioned at a certain distance from another value, and I know the other coordinates, I can set its coordinates.

I do this for as long as I still haven't found the coordinates of the `SHOVEL` location. This works as there all relations between the locations in this graph section are direct and quite linear.

## Part 2

For part 2 I started extending my solver, as I found a few ways more to discover new coordinates:
- sometimes a location (`A`) sits from the exact same distance from two unknown locations as _another_ location (`B`) sits from those two exact same locations, so we don't know the location yet, but we do know that those locations are in the same spot (`A == B`);
- instead of comparing two locations, I could sometimes derive the coordinates of a location by combining three instructions;
- I saw that I could reverse instructions to add new info to my solver: if `C` is a certain distance from `D`, I could multiply the `x,y` coordinates by `-1` each and say that `D is -x,-y from C`. So I started adding all instructions in reverse to my solver too and was able solve another bunch of coordinates.

I also saw that there were a sort of parallelograms where I could maybe solve coordinates by combining four locations, but then my data structure got in the way and I already needed quite a lot of code, still not having solved the majority of the given locations. So I decided this may be the right track, but certainly not the right data structure. And my code was handling all the different situations where I needed a more generic solver of all of those equations (because that's what they are).

At this point I started Googling for a way to solve a large number of equations in one go and landed on _'Gaussian elimination'_. This is an algorithm where you place all of your linear equations in a table, where each variable gets its own column and each equation gets its own row. The last column holds the constant of the equation. In my case, I put two rows at the end, one for the `x` coordinate and one for the `y` coordinate. Then you work your way down the rows and transform the table in such a way that you get a value of `1` in the column of the corresponding variable and a `0` for any other column. When your down, the result for the specific row and column gives you the coordinates in the last two columns.

First, let's transform our instructions into equations suitable for Gaussian elimination. We have three different types of instructions:
- `A is at 10606,13707` is the easiest one, as that is a known variable, so: `1 * Ax = 10606` and `1 * Ay = 13707`;
- `B is +17,-161 from A` is easier to see individually: `B = A + 17` and `B = A - 161`, or in other words: `B - A = 17` and `B - A = -161`. So that would translate to the rule one `B` and minus one `A` equals our constant;
- `SHOVEL is between F and C` would translate to `SHOVEL = (F + C) / 2` (applicable for both coordinates individually), as `SHOVEL` is in the middle of both locations `F` and `C` so their individual coordinates are the average of both locations. This is a bit difficult to put into a table as described above, so we need to phrase this differently: `2 * SHOVEL = F + C`, or in other words one `F` and `C` together make two `SHOVEL`. But.. we don't have a constant to put in our last column, so again, we need to rephrase to introduce a constant. That constant would be `0`, thus: `0 = F + C - (2 * SHOVEL)`. So, one `F` and one `C` minus two `SHOVEL` is zero, is the same as `SHOVEL` sits exactly in between `F` and `C`.

Now we have transformed the instructions into equations, I can start parsing the input and store those instructions into a `Rule`:
- `location is at x,y` becomes `1 * location` and I store the values `x` and `y`;
- `location is x,y from other location` becomes `1 * location` and `-1 * other location` and I again store the values `x` and `y`;
- `location is between one and another location` becomes `-2 * location`, `1 * one location` and `1 * another location` and I leave the values `x` and `y` blanc as our constant here is a zero.

Then we need to put all of the rules in a table, a two-dimensional `double[,]`. I use a double because the results (or constants) in the last column can be decimal values when dividing (or multiplying by a fraction). That's also the reason I compare with `1e-9` instead of `0` when checking if a value is zero (`< 1e-9`) or non-zero (`> 1e-9`), to account for minor rounding differences. The width of the table is two columns wider than the number of rules to house the two resulting columns. You could have to separate tables for the `x` and `y` values but the solving procedure would be exactly the same so it's easier to do it in one pass. Let's take the example input from the puzzle description:
```
A is at 10606,13707
B is +17,-161 from A
C is -91,+60 from D
E is at 10379,13888
G is +0,-0 from H
SHOVEL is between F and C
F is at 9960,13817
D is between E and B
```
That would become (I parse the locations based on occurrence, so they aren't in alphabetical order perse):

| row | A | B | C | D | E | G | H | SHOVEL | F | x | y |
| :-: | :-: | :-: | :-: | :-: | :-: | :-: | :-: | :-: | :-: | :-: | :-: |
| 1 | 1 | 0 | 0 | 0 | 0 | 0 | 0 | 0 | 0 | 10606 | 13707 |
| 2 | -1 | 1 | 0 | 0 | 0 | 0 | 0 | 0 | 0 | 17 | -161 |
| 3 | 0 | 0 | 1 | -1 | 0 | 0 | 0 | 0 | 0 | -91 | 60 |
| 4 | 0 | 0 | 0 | 0 | 1 | 0 | 0 | 0 | 0 | 10379 | 13888 |
| 5 | 0 | 0 | 0 | 0 | 0 | 1 | -1 | 0 | 0 | 0 | 0 |
| 6 | 0 | 0 | 1 | 0 | 0 | 0 | 0 | -2 | 1 | 0 | 0 |
| 7 | 0 | 0 | 0 | 0 | 0 | 0 | 0 | 0 | 1 | 9960 | 13817 |
| 8 | 0 | 1 | 0 | -2 | 1 | 0 | 0 | 0 | 0 | 0 | 0 |

Now what we need to do, is get a `1` in each column on its corresponding row (so diagonally from the top left to the bottom right) and have the rest be all zeros. This would be our 'solve' section. I can either multiply or divide an entire row by any non-zero number (scale a row) or add or subtract one row from antoher row (combine rows). I walk from left to right for the columns, and from top to bottom for the rows (my current row is my `pivot` row). Whenever I get a `1` in the pivot row for my current column, I set all other rows for that column to zero.
- starting at `A`, I do nothing for my pivot row, because there's already a `1` in the column for `A` on the first row - the fact that the rest are all zeroes as well isn't relevant for now, although that tells us we know the exact value for `A` already (which is indeed, true). Then, I go down from there and for all rows below my pivot row that have another value than `0` (so `Math.Abs(value) != 0` or `Math.Abs(value > 1e-9` in our case to account for rounding differences), I need to _subtract_ my row for the amount found in that row, which is my _factor_. In this case, the second row contains a `-1` so that is my factor, so I subtract the values of my pivot row (1st row representing `A`) with the factor of `-1` (so effectivily `-1 - 1*-1 = -1 - -1 = -1 + 1 = 0`). In other words, adding one time `A` to the second row makes that row `0` for my current column. The only other non-zero values are the `x` and `y` coordinates which become `x = 17 - (-1 * 10606) = 10623` and `y = -161 - (-1 * 13707) = 13546` for row two;
- when I arrive at the second row (increasing `pivot` by one) I find `B` is one so I can leave that value (no need to scale), and work my way down again. I will find that the last row has a `1` too, so the factor of that row is `1` and I need to subtract my current pivot row (row 2) 1 times from row 8. Which means the second column changes to `0` (which is what I want) and the `x` and `y` to `-10623` and `-13546`;
- arriving at the third row, my current column `C` is `1` again so that's okay, I only need to fix row 6 which also has a `1`, so I'll subtract row 3 from row 6 one time, making their coordinates `91` and `-60`;
- then we get at row 4 for column `D` and find that the value is `0`... and we can't work with that as multiplying or adding zero doesn't do anything. We _need_ a non-zero value, so we look for another row in our table that has a non-zero value on that column and _swap_ those entire rows! If there isn't one, we can't solve this column and just proceed with the next column without increasing the pivot row index - that's why that variable is controlled 'manually' in our code and doesn't necessarily follow the column count. And I always only swap with rows below me to not mess up my already solved rows! In this case, the next row with a value in this column is row 6, which holds a `1` for column `D` so we swap row 4 and 6. We don't have to scale anymore and can leave this row as is. Our next column in that pivot row that holds a value is `SHOVEL` with `-2`, and our coordinates become `x = 91` and `y = -60`. But we're still not done with this pivot row, as we still have non-zero values on other rows for this column (row 8) so we also need to _combine_. Let's subtract our pivot row once from row 3 with factor `-2` (effectively adding it twice in this case). This makes the coordinates for row 8 `-10441` and `-13666` now, and sets `SHOVEL` to `-4` coming from `0` and `F` to `2`. Column `E` stays untouched on row 6 because my row 4 value for that was `0` so adding or subtracting doesn't do anything regardless of the factor. My entire fourth column noq is neatly fixed with only one `1`. Notice that I am 'pushing' non-zero values on other columns on my right by doing this, but that doesn't matter as I will fix those when I get there. As you can see, working diagonally like this solves the entire table from left to right in one pass, as I now have this:

| row | A | B | C | D | E | G | H | SHOVEL | F | x | y |
| :-- | :-: | :-: | :-: | :-: | :-: | :-: | :-: | :-: | :-: | :-: | :-: |
| 1 | 1 | 0 | 0 | 0 | 0 | 0 | 0 | 0 | 0 | 10606 | 13707 |
| 2 | 0 | 1 | 0 | 0 | 0 | 0 | 0 | 0 | 0 | 10623 | 13546 |
| 3 | 0 | 0 | 1 | 0 | 0 | 0 | 0 | -2 | 1 | 0 | 0 |
| 4 | 0 | 0 | 0 | 1 | 0 | 0 | 0 | -2 | 1 | 91 | -60 |
| 5 | 0 | 0 | 0 | 0 | 0 | 1 | -1 | 0 | 0 | 0 | 0 |
| 6 | 0 | 0 | 0 | 0 | 1 | 0 | 0 | 0 | 0 | 10379 | 13888 |
| 7 | 0 | 0 | 0 | 0 | 0 | 0 | 0 | 0 | 1 | 9960 | 13817 |
| 8 | 0 | 0 | 0 | 0 | 1 | 0 | 0 | -4 | 2 | -10441 | -13666 |

Let's pick up the pace for the other rows and columns:
- `E` is zero, I need to swap Swap 5 and 6. Now `E` is `1`. Subtract row 5 from row 8, which becomes `E = 0, SHOVEL = -4, F = 2` and `x,y = -20820,-27554';
- then row 6 for `G` which is is alreadfyy 1, and all other rows are `0` for that column so we're good - no changes needed;
- for `H`, row 7 doesn't hold a value, but there also isn't any other row left that does, so we cannot solve `H`. We will not increase our pivot row and stay at row 7 while moving onto the next variable or column;
- now we get to `SHOVEL`, which is `0`, but we can swap rows 7 and 8 and now we have value `-4` in our current column. We need to scale, multiplying all values of that row by `1 / -4 = -0.25` so `SHOVEL` becomes `1` and `F` becomes `-0.5` and its `x,y` values `5205,6888.5` (here you see we have decimal values in between, but that's only temporary for this puzzle as we're not done with the full elimination and the outcome should be integer values, but this also shows we cannot round to integers while solving)';
- lastly, we step onto row 8, where in this case we find a `1` in column `F`, so that's good, but we also see a non-zero value in row 7, so we need to fix that. Let's subtract our row times the `-0.5` factor of that row to make row `0` on column F. That means the `x` and `y` value of row 7 now will be `5205 - (9960 * -0.5) = 5205 - -4980 = 10185` and `6888.5 - (13817 * -0.5) = 6888.5 - -6908.5 = 13797`.

After processing all rows and columns, this is our result:

| row | A | B | C | D | E | G | H | SHOVEL | F | x | y |
| :-- | :-: | :-: | :-: | :-: | :-: | :-: | :-: | :-: | :-: | :-: | :-: |
| 1 | 1 | 0 | 0 | 0 | 0 | 0 | 0 | 0 | 0 | 10606 | 13707 |
| 2 | 0 | 1 | 0 | 0 | 0 | 0 | 0 | 0 | 0 | 10623 | 13546 |
| 3 | 0 | 0 | 1 | 0 | 0 | 0 | 0 | 0 | 0 | 10410 | 13777 |
| 4 | 0 | 0 | 0 | 1 | 0 | 0 | 0 | 0 | 0 | 10501 | 13717 |
| 5 | 0 | 0 | 0 | 0 | 1 | 0 | 0 | 0 | 0 | 10379 | 13888 |
| 6 | 0 | 0 | 0 | 0 | 0 | 1 | -1 | 0 | 0 | 0 | 0 |
| 7 | 0 | 0 | 0 | 0 | 0 | 0 | 0 | 1 | 0 | 10185 | 13797 |
| 8 *| 0 | 0 | 0 | 0 | 0 | 0 | 0 | 0 | 1 | 9960 | 13817 |

As you can see, we were not able to solve both `G` and `H`, but that doesn't matter as we don't need them. And by the way, this makes sense as our instruction `G is +0,-0 from H` basically said they there are equal (which is also something you can ready in our table), but not what the coordinates are, and they also do not appear in any other instruction of this graph.

Anyway, now we can simply read this answer, having derived the `x,y` coordinates of all values but `G` and `H`: look at the column of the variable (the location) we want to know, which is `SHOVEL` in this case, and that find the row that holds the value `1`. Then, read the `x` and `y` coordinate from the last two columns and we have our answer.

In pseudo code, this solver would be:
```
- set pivot row to 0
- loop over all columns (locations)
- if current column at current pivot row equals 0, swap row with next row that holds a value for the current column
- if we have a value in the current column (and if applicable, the swapping succeeded), continue to clean up this column
- if the current column value of our pivot row isn't 1, multiply all values in this row with the scale factor 1 / value
- for all other rows below the current one, the same column, find rows that aren't 0 in this column and make them 0
  by adding the right amount of pivot rows to it
- if our row held a value, increment pivot to the next row
```

It's amazing how quick and efficient this method is. I think it's really cool that it allows you to solve the entire set of equations by just doing one pass over the entire set of instructions. I did need to look up the math behind this to find the solution to this puzzle, but the implementation is mine and I learned a lot while doing so!

### Optimization - 35 ms to 10 ms

While my solution wasn't slow, I am looking into each of my solutions after solving all puzzles to learn from the impact of data structures, look ups, and anything that impacts performance in general. For this solution, I was surprised to discover switching over a few data types made a huge impact:
- I switched my column collection from `List<string>()` to `Dictionary<string, int>()` for direct lookup;
- I changed the array for storing the table from a multi-dimensional `double[,]` array to a stacked `double[][]` array.  This turns out to be way faster because it avoids bound checks, and I now can also perform the row swap without a loop that copies all values and instead just directly swap the sub-array references - this change alone saved me 10 ms;
- I changed the `Dictionary<string, int>()` in my `Rule` class for storing the values of the rules to a `List<(int col, int val)>` with a fixed size of `3`, also utilizing the fact that my columIndex now holds the location names and their reference to the correct column index, so I just have to store the column index for each rule instead of the name as a string;
- I used two separate `int` values for storing the `x` and `y` values instead of allocating an `int[] result` for those coordinates that only contained two values anyway, saving me a bunch of array allocations - and arrays are reference types while integers are value types;
- for the `x`-loop nested in the column loop of my solving section I now start at `col` instead of `0`, because Gaussian elimination always looks forward anyway from my current column and row so there's no need to start from 0 on each loop.

It's funny that in one case, the List was actually slower because I needed to use `Contains()` to find a value in it - something that could be fixed by using a Dictionary, while in the other case the Dictionary was actually slower and the List way faster. The difference is that the latter only stored one to three entries, and there are _a lot_ of rules, so I get a lot of dictionary allocations for just a bunch of tiny collections, while I only ever loop through all results anyway (one scan pass) so the List object here is more kind for memory consumption. And for the first scenario, we're talking about the cost of doing searches that start from 0 that could be avoided by using a Dictionary where a direct lookup outweighs the cost of the dictionary allocation in the first place.

All in all, I'm quite surprised by the massive gain of just using different data structures for this solution!

