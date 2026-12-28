# Solutions to Day 7: Lava Flows

*For the puzzle description, see [Advent of Code 2026 - Day 7](https://adventofcode.com/2026/day/7).*

Here are my solutions to the puzzles of today. Written chronologically so you can follow both my code and line of thought.

## Part 1

x

## Part 2

x

### Optimization - 35 ms to 10 ms

While my solution wasn't slow, I am looking into each of my solutions after solving all puzzles to learn from the impact of data structures, look ups, and anything that impacts performance in general. For this solution, I was surprised to discover switching over a few data types made a huge impact:
- I switched my column collection from `List<string>()` to `Dictionary<string, int>()` for direct lookup;
- I changed the array for storing the table from a multi-dimensional `double[,]` array to a stacked `double[][]` array.  This turns out to be way faster because it avoids bound checks, and I can perform the row swap without a loop that copies all values and instead just directly swap the sub-array references - this alone saved me 10 ms;
- I changed the `Dictionary<string, int>()` in my `Rule` class for storing the values of the rules to a `List<(int col, int val)>` with a fixed size of `3`;
- for the `x`-loop nested in the column loop of my solving section I now start at `col` instead of `0`, because Gaussian elimination always looks forward anyway from my current column and row so there's no need to start from 0 on each loop;
- I used two separate `int` values for storing `result0` and `result1` instead of allocating an `int[] result` that only contained two values anyway, saving me a bunch of array allocations - and arrays are reference types while integers are value types. 

It's funny that in one case, the List was actually slower because I needed to use `Contains()` to find a value in it - something that could be fixed by using a Dictionary, while in the other case the Dictionary was actually slower and the List way faster. The difference is that the latter only stores one to three entries, and there are _a lot_ of rules, so I get a lot of dictionary allocations for just a bunch of tiny collections, while I only ever loop through all results anyway (one scan pass) so the list here is more kind for memory consumption. And for the first scenario, we're talking about the cost of doing searches that start from 0 that could be avoided by using a dictionary where a direct lookup outweighs the cost of the dictionary allocation in the first place.

All in all, I'm quite surprised by the massive gain of just using different data structures for this solution!

