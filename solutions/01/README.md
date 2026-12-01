# Solutions to Day 1: Dusty Shed

*For the puzzle description, see [Advent of Code 2026 - Day 1](https://adventofcode.com/2026/day/1).*

Here are my solutions to the puzzles of today. Written chronologically so you can follow both my code and line of thought.

## Part 1

Not sure yet if this is the quickest and cleanest approach, but I built up a Dictionary<int, int> with the IDs and a counter for the number of occurrences, and than sorted that on value (occurrences) descending, multiplying the first three keys.

## Part 2

The only thing I change for the second parts was removing 'Descending' from my 'OrderBy' query to get the three keys with the lowest occurrence. 