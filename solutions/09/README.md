# Solutions to Day 9: Peaceful Parlor

*For the puzzle description, see [Advent of Code 2026 - Day 9](https://adventofcode.com/2026/day/9).*

Here are my solutions to the puzzles of today. Written chronologically so you can follow both my code and line of thought.

## Part 1

The first part wasn't super hard, but a bit fiddly. I don't like the input format and my data structure that followed from that, sticking to the map of characters to interpret connections, but it works.

I loop over the map, and store obstructions per direction up, right, down and left in a `bool[]`. If the current tile is surrounded by either the mainboard edge, a real obstruction `#` or a symbol that keeps me from connecting to it (for example, an `L` to miy right), I flag that direction as obstructed. Then, if I see obstructions on two sides of the current tile, I can derive the shape for this tile from that: if a tile is obstructed on the north and east, it only can hold a `7` to satisfy the rules. Because every tile has exactly two open connections and two obstructions around it.

Then, we are going to do a bit more magic, because if we have a single obstruction, but also a known adjacent connection, we can possibly also derive the required shape for that tile from that: if a tile has an open connection to the right and to the left, it must be a `-`. If a tile has an obstruction on either side (horizontally) but we don't know the adjacent north and south tiles yet, it still only can be a `|`.

This exercise fills in a lot of unknown tiles, or 'traces' as they call them. But these new traces give us new information for adjacent tiles again, so I repeat this `deduceShapes()` function body until I no longer see any changes - which means I found all possible traces I can derive like this. And that gives me my answer, after calculating the print time given the formula `basePrintTime * (1 + y * 1 + x * 1000)`.

## Part Two

### TL;DR: my solution

This readme got quite elaborate, because I rebuilt my solution multiple times from the ground up, until I was satisfied with the speed and cleanliness of my solution. In short, what I ended up doing on top of the part 1 solution
- I start traversing all paths I can already find using DFS: I start on a random trace that isn't damaged and traverse both ways until I find the end of the path, and store that in a list of paths;
- I store the 'open' state of each (damaged) trace into each direction and update those when I find 'impossible routes or connections';
- when a damaged trace is left with only two open connections to another tile, I can repair it;
- I start looking for loops in a very simple way: if the first damaged traces on each end of a path have an 'open' connection to each other, I remove those connections as they aren't possible as they would create a loop;
- I loop over all damaged traces and see if there are any that can now be repaired (given the new information) - if so, I turn them in a single trace tile length path;
- I loop over all paths and stitch ends together of paths that touch each other, effectively merging multiple paths into one;
- I loop over these functions `removeLoops()`, `repairScatteredTraces()` and `stitchPaths()` until there are no damaged traces left.

### Original attempt

Now let's go back to my original journey in a chronological order:

This second part had me stuck for a while, I couldn't see how to solve this at first. So I started with adding a `prepareOptions()` and `deduceOptions()` function that loop over the board in much the same way, but now I write down all possible trace shapes per tile and remove any that wouldn't be valid. I thought this might help a bit in limiting the amount of possible solutions and maybe deriving the solution, or trying out different sets per unknown group of traces, but this didn't bring me anywhere actually. In hindsight, I think this step isn't necessary at all anymore. But it's still in my solution.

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

### Rebuilt from scratch - 936 ms to 237 ms

After solving all puzzles, I came back to this one (specifically the second part) because I didn't like my solution and thought it was a bit of a mess. I rebuilt the solution from the ground up with the goal I had in mind in the first place: I only wanted to the discovery of possible traces and path traversing once, and then only loop over the part that removed loops, and from there I want to gradually build out the existing paths instead of re-exploring them from scratch each time. I also dropped the heavy `Node` graph with edges and used the 2D array map as the foundational data structure, where each direction has a `bool` value to indicate if there's a valid (or still possible) connection to another trace.

It took me a lot of time to figure out how to do this, and I also needed to do a few other things, like stitching paths that touched each other after removing the loops, and handling orphaned traces. Again, I learned a lot on the situations that occur. And with a bit of persistence I managed to get it fully functional. Only one initial DFS for traversing the paths in either direction (starting from the part 1 situation, which it also computes first of course) and then looping over the functions:
- `removeLoops()`
- `stitchPaths()`
- `deduceOptions()`
- `connectEnds()` _(this one finds loose ends that can be joined to an existing path and repairs known traces that are not yet set)_
- `stitchPaths()` _(I can to do this again after connecting the loose ends, which saves me doing multiple `removeLoops()` calls)_

And after looping over these quite self-explanatory functions all the traces get repaired, without any further pathfinding!

The upside of all this is that my code now runs way faster, also making me reach my 'sub 1 second'-goal for the entire 2026 solution set, and that my code doesn't contain redundant data structures or runs unnecessary duplicate code. Still though, I'm not happy with my solution, as the code still feels quite clunky and it's even more lines than before... there has to be a better data structure and a more efficient approach, which leaves room for a third attempt, but I already spent enough time on this puzzle so I'll leave it at this for now.

### Further optimization and Object Oriented rebuild - 236 ms to 118 ms

I gave my solution some more thought, and came to the conclusion that I liked my algorithm but not the way I implemented it. I stuck to the grid structure too much, had too much loops (grid scans), and I spotted even more unnecessary logic (the 'option deduction'). So I started over from scratch _again_, this time based on my second implementation from a functional perspective, but with a number of changes. I:
- took a way more object oriented approach, where each trace kept track of its own state and updated their neighbours accordingly;
- stored references to neighbours in each trace object, so I didn't have to constantly walk over the grid to look them up;
- moved the shape deduction logic into the `Trace` object itself, so I can make it guard its own integrity;
- removed a lot of grid scanning code, as I now can use object references for everything (also for traversing paths);
- removed the option deduction, I simple only need to know whether a trace is still damaged (equals more options) or not;
- kept track of the list of damaged traces and looped over that instead of the entire grid to repair traces;
- and renamed the functions and class names and members to be more descriptive.

This not only kept my code cleaner, smaller, and easier to follow, but also made it possible to ensure updated states on all traces, damaged or not. And due to the option deducting being removed, and the shape deduction being object specific, I can now specifically update touched traces that I am repairing instead of doing full scans to update the state of the entire mainboard.

This makes the number of loops way lower, and my search space automatically shrinks due to the `List<Trace> damagedTraces` getting smaller when repairing the board, as well as the number of paths in the `List<(Trace, Trace)>` collection (the more traces I repair the longer the paths get and thus the less paths I have, and thus the less checks for loops on each iteration). The latter already was the case for my previous solutions, but due to the inefficient data structure I still had to do numerous scans of the entire grid. By being able to drop that, I can now really leverage my shrinking search space characteristic of the algorithm.

On top of my main loop, my core loop now is:
- `removeLoops();`
- `repairScatteredTraces();` _(this used to be connectEnds(), but I removed some now redundant code and now only focus on isolated traces)_
- `stitchPaths();`

I also don't have to do a duplicate stitch paths anymore, and I don't have to recall `deduceOptions()` multiple times - in fact, that whole function and logic disappeared from my algorithm! As mentioned above, I found out my algorithm works fine without scrapping options along the way, a trace is either repaired or damaged, and based on the amount of open connections to other traces I know when I can decisively repair a trace.

I now can repair the entire mainboard in just 17 passes, and apart from the first one, none of the 16 following passes does a grid scan anymore, at all:
```
Initial state: 13278 damaged traces
 1: 1960 damaged traces
 2:  749 damaged traces
 3:  418 damaged traces
 4:  233 damaged traces
 5:  151 damaged traces
 6:   96 damaged traces
 7:   63 damaged traces
 8:   47 damaged traces
 9:   40 damaged traces
10:   36 damaged traces
11:   30 damaged traces
12:   28 damaged traces
13:   24 damaged traces
14:   16 damaged traces
15:   11 damaged traces
16:    6 damaged traces
17:    0 damaged traces
```
Unsurprisingly though (or not?), my solution was considerably slower than the last one (330 ms)! But I think it looks and reads way better, I am way more proud of the solution now, and it's even 160 lines of code smaller! Still, the object comparison I think is quite heavy. Having objects is easy, but checking if trace object match each other (for the stithcing for example) is costly.

So I changed two more things:
- I switched to 1D array instead of 2D array for my `traceMap[]` so I can now use a single integer as a position index;
- I changed the path object tuple to an integer index tuple for referencing objects in the grid, which works fine for look up, but makes a comparison an integer comparsion instead of an `Object.Equals()` which is way faster.

This way, I can still read properties from objects when I have a _known_ reference, but when I'm scanning and comparing objects, I can use value type int variables. This made all the difference! The runtime of this version dropped to `117.9 ms`, which is even twice as fast as my second version. Now I'm happy with the code, the algorithm / logic, and the performance!

### Another huge performance win! - 118 ms to 13 ms

I finally arrived at the speed I think matches the efficiency of my algorithm! I still had a few inefficient O(n^2) nested scans which could be turned into a direct O(1) array lookup and still did array cloning in a loop. What I changed:
- removed the `List<int> visited` from my path traversal when finding all connected paths initially. As I only need the start element and the one before the last (as the last node I step on is a damaged trace, so the previous node actually is the end of the path), I could change my code to keeping track of the `start`, `previous` and `current` index only, which is 3 integer values and avoids the need to clone my `[.. visited]` array altogether when traversing. To check if I already visited a node I could simply do a direct look up in my `discover[]` array - which I already had! This is far cheaper than doing a `visited.Contains()` for every node;
- the biggest win is that when stitching paths (directly together, as well as across one collective joining damaged trace) I did a search through my list of paths to see if there is a path that connects to the neighbour of either a path or an orphaned (damaged) node. This is super expensive as I need to loop over _all_ paths for _all_ paths, twice, and also _all_ paths for _all_ damaged traces. Instead, I added a `rebuildEndpointMap()` function and an `int[] pathEndpoint` that holds the path index per node on the mainboard. This means I now have to scan the path list once (which also gets smaller along the way) and store the path indexes on all the different node indexes. This means transforming **two** separate O(path^2) and a O(path * damagedTraces) look up into O(1) look ups!
- Lastly, I also replaced `while (paths.Remove((-1, -1))) ;` with `paths.RemoveAll(p => p.trace1 == -1);`. As it turns out, the latter statement only needs _one_ pass, whereas the initial removal of all redunandt path objects (the function `.Remove()`) scans from index 0 and shifts the entire rest of the list left each time it removes an entry. So change also has a big impact by going from O(n2) to O(n).