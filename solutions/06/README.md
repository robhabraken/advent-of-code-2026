# Solutions to Day 6: 

*For the puzzle description, see [Advent of Code 2026 - Day 6](https://adventofcode.com/2026/day/6).*

Here are my solutions to the puzzles of today. Written chronologically so you can follow both my code and line of thought.

## Part 1

First I created code that builds up objects of all lights and then connects them all based on the puzzle input, so I have a list of nodes and know which ones they are connected to.

Corners, edges and lights in the middle can be recognized by their edge count: a corner node only has 2 edges or connections to other nodes, a node at the edge except the ones on the corners always have 3 edges, and every node in the middle of the grid has 4 edges. I can traverse the edge of the grid by starting at a corner (the first light with 2 edges I encounter) and then start walking towards the other corner by following these two rules:
- don’t step onto a light that has already been visited;
- only step onto a light that has less then 4 edges.

When I then find a light that has only 2 edges, I arrived at the other corner.

I quickly found all four edge paths by applying these rules in my algorithm. These path traversals are linear (one way, one direction) and super cheap, only 41 items to discover each.

Now, it took me a while to come up with the following, but at one point I thought: it is also easy to walk the adjacent path (the path parallel to the edge, one tile into the grid):
- now we may step onto items with 4 edges, but not on already visited items (we don't want to go backwards);
- and _only on items that themselves are directly connected with a light in my previously found path (the edge)_.

That last rule is very important because it garantuees that we're traversing a straight path that sits parallel and exactly next to the edge! I think that's the core of my solution and to me it's the easiest way to solve this puzzle.

If I then start with a grid edge, and then walk over the perpendicular path (easily defined by the same starting corner but another end node), I can scan or read the grid line for line. This allows me to quickly map the entire grid without complex path finding algorithms. So, the first grid edge is going to be the reference path for building up the adjacent 'layers', and the perpendicular grid edge gives me the list of first tiles of every new row:

Let's use the example to explain my algorithm:
```
4--9--2
|  |  |
1--6--5
|  |  |
3--8--7
```
The first light I encounter in the puzzle input that has two edges is `7`. When I start walking 'over the edge' (following my first set of rules) I find a path that reads `7, 8, 3` (or the other one, doesn't really matter, whatever shows up first), and a path that reads `7, 5, 2`. When I want to discover the numbers that are parallel to the first edge, I start at the next light on the parallel path (`5`) and look for the next light that is connected to 'a' light that I found in my edge path - only `6` satisfies that condition, and then I step onto the next. This way, I can find the path `5, 6, 1` and know where that is. Now I can repeat that by using that new path as my reference path instead of the edge, and then recursivly discover the entire grid structure of all of the lights.

For part 1, I walk the perpendicular path to half of its length, and then take the middle item of my last path - and that’s my answer. There's no need to discover the entire grid, and once I have the edge path and the perpendicular path I know the dimensions of the grid and thus the location of the middle item.

## Part 2

For part 2, I used the same algorithm, but instead of stopping halfway, I map the entire grid and also add coordinates while scanning (but only for the lights I need to know the location of). I also removed the `&& conn.connections.Count >= 3` condition in the `walkAdjacent()` function, which was an optimization to avoid stepping onto edges (as I needed to go only halfway I would never reach the other corners of the grid anyway), but despite not being much of an optimization anyway, I now need to map out the entire grid, so that condition has to go.

The first light I encounter that sits on a corner will be my `0,0` point, I just 'assume' this orientation as a starting point for further reference. So the `x,y` positions I store are of my arbitrary grid orientation.

Then I've hard coded the puzzle input coordinates (my code would work as well if you would change those to other values):
```
(int x, int y) coordinate1 = (47, 30);
(int x, int y) coordinate2 = (29, 59);
(int x, int y) coordinate3 = (56, 35);
```
I fix the orientation and rotation of the grid as follows:
- I check the distance on the x-axis between coordinate 1 and 3, if that isn't the same as in the given coordinates, I need to flip the `x` and `y` coordinates (which actually is the same as rotating the grid 90 degrees). This is true because if the grid is in the same orientation as the reference coordinates, the distance between coordinate 1 and 3 would be `9` on the x-axis and `5` on the y-axis. I take the absolute value of the difference to ignore direction, but at least the distance should be equal. If not, the grid is rotated (and I would find `5` on the x-axis and `9` on the y-axis here). If the `Abs` value between the `x` values of my grid's `light 3` minus `light 1` does not match that of the reference coordinates, I simply swap all `x` and `y` values in my grid.
- I check if the polarity matches by subtracting my `light 1` form `light 3` and that of the reference coordinates, and if you would subtract them from each other, the result should be `0` if the polarity matches: if the are both going up they are positive, so my grid's coordinates would be `36 - 27 = 9` and that of the reference coordinates `56 - 47 = 9`. And `9 - 9 == 0` proves it's the same polarity. If they both would be negative (counting down from coordinate 1 towards coordinate 3) than `-9 - -9 == 0` still is true, but if the polarity doesn't match `-9 - 9 = -18` or `9 - -9 = 18` both would give a different result than `0`. If so, I need to multiple my delta with `-1` to fix the polarity - the `xFactor` and `yFactor` (because this is a separate calculation per axis, as it differs per puzzle input and per orientation whether each of the axis actually is inverted).

Then I simply take coordinate 2 and add the resulting difference between _my_ `light 2026` and `light 2` on each axis, while also multiplying each axis with its own factor to fix the polarity:
```
var x2026 = coordinate2.x + ((lights[2026].x - lights[2].x) * xFactor);
var y2026 = coordinate2.y + ((lights[2026].y - lights[2].y) * yFactor);
```