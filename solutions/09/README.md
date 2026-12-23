# Solutions to Day 9: Peaceful Parlor

*For the puzzle description, see [Advent of Code 2026 - Day 9](https://adventofcode.com/2026/day/9).*

Here are my solutions to the puzzles of today. Written chronologically so you can follow both my code and line of thought.

## Part 1

The first part wasn't super hard, but a bit fiddly. I don't like the input format and my data structure that followed from that, sticking to the map of characters to interpret connections, but it works.

I loop over the map, and store obstructions per direction up, right, down and left in a `bool[]`. If the current tile is surrounded by either the mainboard edge, a real obstruction `#` or a symbol that keeps me from connecting to it (for example, an `L` to miy right), I flag that direction as obstructed. Then, if I see obstructions on two sides of the current tile, I can derive the shape for this tile from that: if a tile is obstructed on the north and east, it only can hold a `7` to satisfy the rules. Because every tile has exactly two open connections and two obstructions around it.

Then, we are going to do a bit more magic, because if we have a single obstruction, but also a known adjacent connection, we can possibly also derive the required shape for that tile from that: if a tile has an open connection to the right and to the left, it must be a `-`. If a tile has an obstruction on either side (horizontally) but we don't know the adjacent north and south tiles yet, it still only can be a `|`.

This exercise fills in a lot of unknown tiles, or 'traces' as they call them. But these new traces give us new information for adjacent tiles again, so I repeat this `deduceShapes()` function body until I no longer see any changes - which means I found all possible traces I can derive like this. And that gives me my answer, after calculating the print time given the formula `basePrintTime * (1 + y * 1 + x * 1000)`.

## Part Two

The second part had me stuck for a while, I couldn't see how to solve this at first. So I started with adding a `prepareOptions()` and `deduceOptions()` function that loop over the board in much the same way, but now I write down all possible trace shapes per tile and remove any that wouldn't be valid. I thought this might help a bit in limiting the amount of possible solutions and maybe deriving the solution, or trying out different sets per unknown group of traces, but this didn't bring me anywhere actually. In hindsight, I think this step isn't necessary at all anymore. But it's still in my solution.

_Mind that I want to refactor or even redo my entire p2 solution of today, as I think it can be done in a much better way now that I know how to do it.. I'm happy that I was able to solve it without help, but the code shows the journey to getting there a little too much, and the data structure turned out to be quite awful for what I needed to do. In the end, I stopped optimizing and just looped over the code multiple times to find the answer, but that also reflects in the slow runtime of 936 ms. I think if I write up a fresh approach, it can be done much quicker, more efficient and with less code too._

After a day or so, I got the idea to traverse the paths of the pieces of traces that do connect properly. Initially, I did this to simplify the graph and maybe limit my search area. Eventually, this turned out to be part of the solution, but not in the way I invisioned! Anyway, I added a DFS function named `traversePaths()` that starts anywhere on a known trace tile and searches both ways, to connect the ends to each other directly. Then I added a `buildCondensedGraph()` function that connects all ends of the trace paths I found with the option tiles I found. I added a `Node` class and made them connect to each other in this graph based on direction. Then, I got stuck again, as of course, doing a bruteforce DFS to try all possible paths doesn't work. But I also couldn't see how to solve the remaining tiles. I printed out the result thus far, but this didn't help me at all.

Then, after another day, I thought, let's replace the characters used by the puzzle to depict traces with actual ASCII symbols that properly connect up to each other, to make the paths I've found a bit more visible..

Here's a piece of the output (the numbers in this graph show the amount of possible shapes for each tile):
```
││┌┘└┘│┌┐└──┐└┐#└─────┐┌─┘└┐│└─┐└┘│││└┐22┌─┘││#┌┐└┐└┘││└┘││┌┘#└──┐│└┘└─────┐││23┘└┐│└┘┌┘└┐││││┌─┘┌┘│││││┌232│┌┘└───┐└──┐┌┐┌┐#┌┐││││└┐┌┘│││└┐
│└┘┌─┐│││┌─┐└┐└────┐┌22└┐#┌┘└┐#└─┐└┘│┌┘└┘└┐┌┘└┐││┌┘┌─┘└─┐││22─┐#┌┘└┐┌┐#┌┐┌─┘└┘22─┐└┘┌─┘┌─┘││││└─┐└┐││└┘│└232┘│┌┐#┌┐│┌──┘││││┌┘└┘││└─┘└─┘││┌┘
└┐┌┘┌┘│││└┐│#└┐┌22┐│└23┐│┌┘┌─┘┌──┘┌─┘└───┐│└┐┌┘││└┐└┐┌┐#│││22─┘┌┘┌─┘││┌┘│└───┐└──┘┌─┘┌┐└─┐││││┌─┘┌┘└┘┌─┘┌┐└┐┌┘│└┐│22│┌┐┌┘└┘│└──┐││┌─┐┌─┐└┘└┐
#└┘#└┐└┘22┘└┐┌┘│22┘└┐#2┘└┘┌┘┌┐└─23322─┐┌─┘└┐││#││#│┌┘││┌┘│││#┌─┘┌┘┌┐││└┐│#┌┐#└───┐│┌─┘└┐┌┘└┘22└─┐│┌┐┌┘┌┐││┌┘└┐│┌┘│3632││┌──┘┌─┐│└┘└┐└┘#└──┐│
┌──┐#└──22┌┐│└─┘└──┐└┐2┐┌┐└─┘│#┌233┘2┐││┌22┘│└─┘│┌┘└─┘│└┐││└┐└─┐└─┘└┘│┌┘└─┘└─┐┌──┘└┘┌──┘└─┐┌2332┘└┘││#│││└┘┌─┘│└┐│2332┘│└──┐└┐│└22┐└────┐┌┘│
22┐└────┐└┘││┌┐##┌┐└┐22└┘│┌─┐└┐└─┐222┘└┘└22┐└┐┌─┘└───┐└─┘└┘┌┘┌─┘┌────┘└┐┌────┘└──┐┌─┘┌┐#┌─┘│┌┘33┌┐┌┘└┐││└─┐22┐└┐└┘└┘└──┘┌┐┌┘┌┘│#22│┌22──┘└┐│
22┘┌───┐│┌┐│││└┐┌┘2333└┐┌┘└┐│┌┘┌┐││└─┐┌────┘#│└─┐┌┐┌┐└─┐┌─┐└─┘┌┐└┐┌┐┌──┘│#┌┐#┌┐┌┐│└──┘└┐└─┐││┌33│││┌─┘││#┌┘2332┘┌───────┘└┘#│┌┘┌┘└┘└33───┐││
└──┘┌──┘└┘│││└┐│└─3662┐└┘┌─┘└┘┌┘││└┐┌┘└──┐┌┐┌┘┌─┘│└┘└─┐││┌┘┌──┘└─┘││└──┐└┐│└┐│└┘└┘┌┐┌┐┌┘┌┐│││└22│││└┐┌┘└┐└┐││22┐│┌───┐┌─┐┌─┐│└┐│┌─┐┌22┌──┘└┘
┌┐┌┐└────┐22│┌┘│┌┐332┐│┌┐└┐#┌22┌┘└┐│└┐┌──┘│││┌┘┌┐└──┐┌┘└┘└┐22┐┌┐┌┐││┌┐#│┌┘│┌┘└───┐│└┘└┘#22│└┘┌─┘││└┐│└┐┌┘┌┘22└─┘└┘┌──┘│┌┘22┘└┐└┘└┐││┌┘└────┐
││││┌22──┘22│└22││2┘┌┘22└┐└┐└33┘#┌┘│┌┘└─┐#││││#││┌┐┌┘│┌─┐#│22┘│││││││└┐││#│└─┐┌──┘└┐┌┐#┌22└─┐│#┌┘└─┘└22│#└┐22┐┌┐┌┐└───┘└─22──┘┌┐┌┘││└──────┘
```
Wow! This made **all** the difference!

I suddenly just _saw_ what I needed to do. For example the group of four `2` tiles on the far left edge, there are two possible solutions. And I knew that there were two possible solutions based on my earlier output:
```
F--7
227L
22J7
L--J
```
..but from that I couldn't tell what was going on. I think they did use these obscure symbols on purpose.

Back to the proper trace graph above: if you connect the two `2`s on the right together vertically, you create a loop, so that can't be the solution. And then it occured to me:
- every two nodes that are both connected to each other, as well as to either end of a single path I found with the `traversePaths()` function, would create a loop and will never be a valid connection!

So as I said, where I thought the paths of connected traces would limit the search area by condensing the graph, they became a vital piece of the puzzle in discovering loops. This is a fun part of AoC: while working on a puzzle you start to understand the data structure more and more, and this can also lead you to the solution. Knowning what I know now, I added a `removeLoops()` function that finds these pairs of unknowning tiles on either end of a connected path, and remove the option from the list of options that would connect them together. And remove their connections in the graph.

Now.. the better way to proceed would be to extend the already found paths with those two new traces and relay their connections to that of the end of the path nodes. But my data structure and multiple ways of storing the grid (the `map[,]` with the symbols, the `Dictionary<int, Node>` graph, the `List<int, int, int, int>` for connected paths, the direction based connections in the `Node` objects and the `options[,]` with open options for symbols per tile) made this super difficult.

So I opted for just looping over all code I had written: deduce shapes, prepare and deduce options, traverse paths, build the graph, and remove any loops. Super inefficient, but it worked and gave me the right answer right away!

When finished with AoC 2026, I think I will get back to this one and redo my data structure, so I can traverse the paths and then only loop over the actual loop detection to solve it. But for now, onto day 10!

## Optimization

After solving all puzzles, I came back to this one (specifically the second part) because I didn't like my solution and thought it was a bit of a mess. I rebuilt the solution from the ground up with the goal I had in mind in the first place: I only wanted to the discovery of possible traces and path traversing once, and then only loop over the part that removed loops, and from there I want to gradually build out the existing paths instead of re-exploring them from scratch each time. I also dropped the heavy `Node` graph with edges and used the 2D array map as the foundational data structure, where each direction has a `bool` value to indicate if there's a valid (or still possible) connection to another trace.

It took me a lot of time to figure out how to do this, and I also needed to do a few other things, like stitching paths that touched each other after removing the loops, and handling orphaned traces. Again, I learned a lot on the situations that occur. And with a bit of persistence I managed to get it fully functional. Only one initial DFS for traversing the paths in either direction (starting from the part 1 situation, which it also computes first of course) and then looping over the functions:
- `removeLoops()`
- `stitchPaths()`
- `deduceOptions()`
- `connectEnds()` _(this one finds loose ends that can be joined to an existing path and repairs known traces that are not yet set)_
- `stitchPaths()` _(I can to do this again after connecting the loose ends, which saves me doing multiple `removeLoops()` calls)_

And after looping over these quite self-explanatory functions all the traces get repaired, without any further pathfinding!

The upside of all this is that my code now runs in only `237 ms` instead of `936 ms`, also making me reach my 'sub 1 second'-goal for the entire 2026 solution set, and that my code doesn't contain redundant data structures or runs unnecessary duplicate code. Still though, I'm not happy with my solution, as the code still feels quite clunky and it's even more lines than before... there has to be a better data structure and a more efficient approach, which leaves room for a third attempt, but I already spent enough time on this puzzle so I'll leave it at this for now.