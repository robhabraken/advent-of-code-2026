# Advent of Code 2026
My solutions to the Advent of Code puzzles for the 2026 edition, written in C#. I did not use AI to solve these puzzles, contrary to my daily work as a software engineer.

| AoC Puzzle | Part one | Part two | P1 metrics | P2 metrics |
| :-- | --: | --: | :--: | :--: |
| [Day 1: Dusty Shed](./solutions/01/) | 1.1 <img src="https://www.robhabraken.nl/img/green.png" title="Solved completely by myself without any help or external input"> | 1.2 <img src="https://www.robhabraken.nl/img/green.png" title="Solved completely by myself without any help or external input"> | <sub>12 LoC / 0.129 ms</sub> | <sub>12 LoC / 0.131 ms</sub> |
| [Day 2: Fulminating Farmland](./solutions/02/) | 2.1 <img src="https://www.robhabraken.nl/img/green.png" title="Solved completely by myself without any help or external input"> | 2.2 <img src="https://www.robhabraken.nl/img/green.png" title="Solved completely by myself without any help or external input"> | <sub>11 LoC / 12.96 μs</sub> | <sub>15 LoC / 0.499 ms</sub> |
| [Day 3: Foggy Forest](./solutions/03/) | 3.1 <img src="https://www.robhabraken.nl/img/green.png" title="Solved completely by myself without any help or external input"> | 3.2 <img src="https://www.robhabraken.nl/img/green.png" title="Solved completely by myself without any help or external input"> | <sub>10 LoC / 0.731 ms</sub> | <sub>19 LoC / 22.61 ms</sub> |
| [Day 4: Perilous Pier](./solutions/04/) | 4.1 <img src="https://www.robhabraken.nl/img/green.png" title="Solved completely by myself without any help or external input"> | 4.2 <img src="https://www.robhabraken.nl/img/green.png" title="Solved completely by myself without any help or external input"> | <sub>45 LoC / 1.691 ms</sub> | <sub>33 LoC / 29.62 ms</sub> |
| [Day 5: Rhythmic Factory](./solutions/05/) | 5.1 <img src="https://www.robhabraken.nl/img/green.png" title="Solved completely by myself without any help or external input"> | 5.2 <img src="https://www.robhabraken.nl/img/green.png" title="Solved completely by myself without any help or external input"> | <sub>38 LoC / 11.96 μs</sub> | <sub>45 LoC / 21.06 ms</sub> |
| [Day 6: Obscured Airfield](./solutions/06/) | 6.1 <img src="https://www.robhabraken.nl/img/green.png" title="Solved completely by myself without any help or external input"> | 6.2 <img src="https://www.robhabraken.nl/img/green.png" title="Solved completely by myself without any help or external input"> | <sub>? LoC / ? μs</sub> | <sub>? LoC / ? ms</sub> |
| [Day 7: Lava Flows](./solutions/07/) | 7.1 <img src="https://www.robhabraken.nl/img/green.png" title="Solved completely by myself without any help or external input"> | 7.2 <img src="https://www.robhabraken.nl/img/yellow.png" title="Searched online for algorithms or inspiration to solve this problem"> | <sub>91 LoC / 1.093 ms</sub> | <sub>111 LoC / 34.66 ms</sub> |
| [Day 8: Word Pass](./solutions/08/) | 8.1 <img src="https://www.robhabraken.nl/img/green.png" title="Solved completely by myself without any help or external input"> | 8.2 <img src="https://www.robhabraken.nl/img/green-yellow.png" title="Solved myself, looked up the triangular number formula and quadratic equation solving"> | <sub>14 LoC / 26.40 μs</sub> | <sub>20 LoC / 1.860 μs</sub> |
| [Day 9: Peaceful Parlor](./solutions/09/) | 9.1 <img src="https://www.robhabraken.nl/img/green.png" title="Solved completely by myself without any help or external input"> | 9.2 <img src="https://www.robhabraken.nl/img/green.png" title="Solved completely by myself without any help or external input"> | <sub>77 LoC / 10.43 ms</sub> | <sub>498 LoC / 935.6 ms</sub> |
| [Day 10: Icy Expanse](./solutions/10/) | 10.1 <img src="https://www.robhabraken.nl/img/green.png" title="Solved completely by myself without any help or external input"> | 10.2 <img src="https://www.robhabraken.nl/img/yellow.png" title="Looked up A* algorithm and inspiration on building the right heuristic function for my case"> | <sub>74 LoC / 3.387 ms</sub> | <sub>164 LoC / 123.9 ms</sub> |
| [Day 11: Sprawling Warehouse](./solutions/11/) | 11.1 <img src="https://www.robhabraken.nl/img/green.png" title="Solved completely by myself without any help or external input"> | 11.2 <img src="https://www.robhabraken.nl/img/green.png" title="Solved completely by myself without any help or external input"> | <sub>42 LoC / 43.08 μs</sub> | <sub>123 LoC / 259.6 ms</sub> |
| [Day 12: Unfathomable Workshop](./solutions/12/) | 12.1 <img src="https://www.robhabraken.nl/img/green.png" title="Solved completely by myself without any help or external input"> | | <sub>160 LoC / 125.7 ms</sub> | <sub>N/a</sub> |
| Total runtime |  |  |  | <sub>1,200 LoC / ~1554 ms</sub> |

### Performance metrics

Each puzzle solution is executed 100 times, excluding the time taken for reading the input file from disk and printing the answer to the console. To account for .NET startup time and potential outliers, I calculate the average (mean) execution time after removing the slowest and fastest measurement. In cases where multiple solutions are implemented for a single puzzle, the table displays the metrics for the fastest or most optimal solution.

### Legend

| Star | Description | 
| :-- | :-- |
| <img src="https://www.robhabraken.nl/img/green.png" title="Solved completely by myself without any help or external input"> | Solved completely by myself without any help or external input |
| <img src="https://www.robhabraken.nl/img/green-yellow.png" title="Solved myself, looked up a math or coding detail"> | Solved myself, looked up a math or coding detail |
| <img src="https://www.robhabraken.nl/img/yellow.png" title="Searched online for algorithms or inspiration to solve this problem"> | Searched online for algorithms or inspiration to solve this problem |
| <img src="https://www.robhabraken.nl/img/orange.png" title="Own implementation based on approach as seen on AoC subreddit"> | Own implementation based on approach as seen on AoC subreddit |
| <img src="https://www.robhabraken.nl/img/red.png" title="Wasn't able to solve this myself, implemented someone else's logic to learn from"> | Wasn't able to solve this myself, implemented someone else's logic to learn from |