# Solutions to Day 10: Icy Expanse

*For the puzzle description, see [Advent of Code 2026 - Day 10](https://adventofcode.com/2026/day/10).*

Here are my solutions to the puzzles of today. Written chronologically so you can follow both my code and line of thought.

## Part 1

This is one of those puzzles that look harder than they are until you look at the actual puzzle input, at least for part 1. I noticed two important things:
- The puzzle descriptions states that "Two robots may not simultaneously occupy the same path or shelter", but this can never be the case, as each robot is isolated in its own area.
- There always is, both in every example as in the real input, only one possible route from the robot's position to the shelter in that area. There are multiple branches, but they always lead to a dead end, and there are never more options to reach the shelter. This means that we don't need to find the shortest path (or fewest instructions required), we just need to find the one possible path to the shelter.

The latter is important for my algorithm choice. I opted for a recursive DFS implementation, where I keep track of the visited `Tile` objects, and step into each possible direction recursively until I reach the shelter. I even make sure that if I find a shorter path, I use that - but the line that assigns the value of `steps` to the `robot.instructionCount` property is only used once for every robot in the end.

The parsing took a little bit of an effort here, as there are multiple individual puzzle inputs in a way. So I created a temp `List<string>` named `regionMap` to collect all lines that belong together, feed them into my `parseRegion()` function that converts every symbol into a `Tile` object (turned out that isn't really necessary and it's quite heavy, but at `3.4 ms` runtime not too much of an issue here), and than create a `Region` object from that that initializes all robots and starts the path traversal.

Then we only need to add the instruction count of all robots per region, and multiple those instruction counts across all regions and we're done.

## Part 2

The second part of day 10 is the opposite of part 1: not fast, not immediately clear what to do (to me at least) and quite difficult to grasp conceptually, or so I initially thought. Maybe this was the hardest puzzle of this year's AoC for me.

At least, I knew that the fact that there is only one valid path per area is going to help limit the possibilities. And I also knew I needed to split up my areas: for part 1 I kept the whole region together as one map, but now I wanted to split each area of each region into a single area (at least virtually regarding coordinates). Because adjacent areas share the same wall that's in between them (a vertical row of `#` symbols) I visualized them as being part of each region and created count offsets for that. This way, I never have to check if I go off the map, as the whole area navigates between `1,1` and the one before last tile vertically and horizontally at the other end (where the shelter is).

After having tried multiple things to no avail, and solving all other AoC puzzles of this edition, I came back to this one and started Googling one ways to solve search algorithms for multiple paths at the same time. What I landed on, surprisingly, is that you can 'just' use Dijkstra or A* by combining the state of each path combined into one unique value. Also, the heuristic has to be based on the shortest distance of each robot to its shelter, and then the longest of those per region - because the number of instructions should be equal for all robots, the shortest path combined can never be shorter than the robot that's the furthest away. This clue was enough for me how to solve it, and on hindsight isn't such a difficult concept after all.

While searching for possible solutions I bumped into a few ideas I wanted to try:
- Using a 1D array to store the map of an area into. This way, I don't have to carry around two values (`x` and `y`) to keep track of the position of the robot, the shelter, but also deltas when moving around. I only have to use a single value. I must say this isn't new to me and I used such a trick before in other situations for AoC solutions, but I never translated a whole map and logic into strictly a 1D approach. Navigating isn't any harder (going left and right is just minus or plus one, and going up or down is just minus or plus the area width), and everything is going to be stored as a single `int index` to keep track of positions.
- The second thing, which was new to me for maps, is the idea of creating a _pre-computed_ array of steps so you have to calculate steps when navigating just once, and that also goes for checking walls and off-grid moves for example. How this works: I have a `steps int[area, index, dir]` array and fill that for each area (first dimension) and for each position (index, second dimension) on the map, and than for each direction I could go to (up, right, down or left from `0` to `3`, as I alway do) I store the index of the position you would land on. If the position is impossible to be at, the value is going to be `-1`. If you would bump into a wall or off the grid, the value would be the same. So for example, if I am at position `8` in the second area (`1`) and above me would be a wall, going up (`0`) would mean I would bump into that wall and thus stay put, so `steps[1, 8, 0] = 8`. An awesome way of creating a very simple and convenient navigation map that we can reuse a lot. Saves logic and time. And if I could go down and my area has a width of `7`, that would mean that `steps[1, 8, 2] = 15`. So in other words, where would I be if I would go down at position `8` in the second area? At position `15`!

Now I've had this, I decided to drop the classed `Tile` and `Robot` all together - for performance reasons, it would be smart anyway to use as few objects as possible, and I didn't need them anymore either now I had this. Just one index position per robot and per shelter, and my step map. _After parsing the area grids, I didn't even need the grid itself anymore either!_

Now I had done the necessary prep work, I started by creating a `distances[area, index]` array that contains the number of instructions (or steps) required to reach the shelter from each possible position on the map. I switched from DFS to BFS, and also introduced a `Queue` for that to avoid recursion (like I used in the first part). So now I knew that if `distances[0, 8] == 8`, it takes at most 8 instructions (or steps) to go to the shelter from the position `8` (which is `1,1` in y,x-coordinates) in area `0`. I need this information to build the heuristic.

The second part of logic is building that heuristic: based on the given list of positions (of each robot in each region) I looped over the regions, and retrieved the `distances[,]` value of that position, and then stored the highest value (which is the shortest path of the collective instruction set, because the `distances` arrary stores all shortets paths per robot I found with the BFS search in my `setDistances()` function).

The third part was the most crucial to the solution: I need to be able to store the `g` (cost) for my A* algorithm per combined state of all robots. For this I wrote a `CreateKey()` function (which I later renamed to `Encode()`, I'll explain why..) and did a simple `string.Join(',', values)` to create a unique key in a native type that I can reference for the combined position of all robots. I also added a `DecodeKey()` function to retrieve the position for that cost and do further moves with the robots on. That function used a `[.. values.Split(',').Select(int.Parse)]` to transform that string back into an integer array. This way, I could store the cost of the combined position, retrieve the key, and do further pathfinding based on that position, store the new cost, et cetera.

Then, it's 'basically' just building a regular A* algorithm using that heuristic and combined key. And much to my surprise, it worked instantly and I had my (last) star!

## Optimizations

### Dropping string splitting - 1.5 sec to 489 ms
The solution ran in about `1.5 sec` which is okay, but not fast. The first thing I immediately changed was removing the `DecodeKey()` function. String splitting is quite heavy, and it occured to me that instead of popping the `key` value itself onto the `PriorityQueue`, I could also pop the original `state[]` array with integers on there, so I don't have to decode it when retrieving an item from the queue. I still needed to store the cost (`g`) for every unique key (combined state) as a native byval type (so can't use an array for that, as it's referenced by object), but I only need one way encription for that so to say.

There is one line where I do need to compare the state with another value though, and that's to check if the robots are all in their corresponding shelter. For that, I introduced the `Equals()` function to compare two `int[]` values by value. A small price to pay for a huge performance improvement.

Loosing the string splitting made my solution over a second faster already!

### Optimizing the heuristic - 489 ms to 236 ms
Then, a colleague of mine said that my heuristic was 'okay' but not as optimal as it could be. The shortest distance often is a good indication, but it can be way of when two robots need to move into an entirely different direction. He shared this example:
```
######    ###
#@..S#    #@#
######    #.#
          #.#
          #S#
          ###
```
In this case, both robots have a shortest distance of `3`, but the solution and thus actual cost is actually `6` because you need to feed in three instructions in two different directions: `RRRDDD` for example.

Very nice to isolate the challenge of finding a good heuristic in such a small and easy to understand example - thanks Jesse!

Based on this tip, I saw I didn't need to store the amount of steps or instructions per position per area, but the amount of instructions in each direction for each position per area.

So instead of having my BFS algorithm count the amount of steps, I made it count the different instructions in each direction. So in the above example the position of the robots would hold the following values:
```
- Robot 1, position 7:    0 up, 3 right, 0 down, 0 left
- Robot 2, position 4:    0 up, 0 right, 3 down, 0 left
- Longest path per robot: 0 up, 3 right, 3 down, 0 left = 6 instructions in total
```
The heuristic value would then be the sum of all the longest paths. So just like before, the longest path between all robots is the shortest possible distance (or number of instructions), but now I would look at the highest value _isolated per direction_ and get the sum of that.

I tried a few different things, actually from a coding perspective an `int[4]` array would be the prettiest solution, but alais, a `(int, int, int, int)` tuple turned out to be considerably faster so I ended up using the uglier solution code-wise.

I was suprised to see this cut my runtime in half! It makes sense though, as it is now much better at estimating the probable shortest distance and it doesn't try and discover paths that _seem_ short but in reality aren't because robots are fighting eachother direction-wise.

### Dropping string concatenation - 236 ms to 124 ms
Still the `CreateKey()` function used string concatenation and I didn't like that for performance reasons. I initially wanted to pack all values in a single integer value, but since one of the regions contained 12 (!) robots / areas, this didn't even fit into a `long` value. Then I came up with an idea, what if I split the values into two separate `long` values and pair them into a tuple?  The first 6 robot positions are stored in the first key and for robot 7 to 12 we have a second key. If there are only 4 robots, the second key stays empty. That's fine.

First I used a multiplier, but then decided to switch to bit shifting to pack the robot positions into a single value for even more performance (and obscurity, but that's allowed for AoC I think). There is an issue though, even two `long` values don't have enough room for 12 separate values, so value 6 and 12 (indexes 5 and 11 actually) make the values flip and go negative. They are unique though, so that's fine. The only issue being I cannot decode them anymore, but I don't actually need that, so that's fine. That's when I decided to name this function `Encode()` because I am encoding the separate robot positions into a unique key that's meant for one way encryption anyway.

I think I ended up with a very efficient and elegant solution, and I never thought I would get it to be this fast. I did have to do a bit of research for this puzzle to be able to solve it, but I learned a lot about heuristics and combined state searches!

### Another tiny optimization - 124 ms to 119 ms

I shaved off another 5 milliseconds by removing the `List<int> visited` collection in my BFS based `setDistances()` function, as I already know if I didn't visit a tile yet, because then its value should be `-1`. Also, I changed the `gScore.ContainsKey()` followed by comparing that key (and thus looking it up twice) into using `gSore.TryGetValue()`.