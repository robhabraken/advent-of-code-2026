# Solutions to Day 2: Fulminating Farmland

*For the puzzle description, see [Advent of Code 2026 - Day 2](https://adventofcode.com/2026/day/2).*

Here are my solutions to the puzzles of today. Written chronologically so you can follow both my code and line of thought.

## Part 1

The next position is the `indexOf()` the instruction in the list of waypoints. If the distance to that position from our current position is negative or zero, we need to move to the next set of waypoints and thus add the loop distance of `6`. I actually never increased the position beyond the first range of waypoints, so my position is always between `0` and `5`. This helps making it easier to calculate and saves me doing modulo calculations. So only the distance is increased towards the total number of steps, but the current position is always bound within a single waypoint range.

## Part 2

While it's easy to think you need to calculate the longest possible distance, I quickly saw it's just sorting the instructions in a descending order, because the furthest waypoint is always the last color in the list of waypoints, and than from there it's always going to be the one before that. The only difference to the original waypoint order (for sorting) is that the furthest waypoint is actually the original position `r`, so I reordered the waypoints to `oygbvr` and sorted the input using that order. From there, it's just running the exact code from part 1.