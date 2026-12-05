# Solutions to Day 4: Perilous Pier

*For the puzzle description, see [Advent of Code 2026 - Day 4](https://adventofcode.com/2026/day/4).*

Here are my solutions to the puzzles of today. Written chronologically so you can follow both my code and line of thought.

## Part 1

Ooh.. this is my least favorite problem type by far. It turned out more doable that I initially thought, but it took me quite a while to come up with the solution in my mind. I first started thinking about a regular expression, but after a bit of playing around I dropped that idea.

Then, I started writing out what would happen if you would try to find a pattern by repeating the first number of characters in a loop, to make things a bit more visual for myself. I took the example input barcode `o??v???y` because it's reasonable complex compared to the others, making it easier to find a theory I think. I've written down a format to build up the test output:
```
{pattern} [{patternLength}]
{barcode}
{output}
```
And when you apply that to the example, you get this:
```
o [1]
o??v???y
oooooooo

o? [2]
o??v???y
o?o?o?o?

o?? [3]
o??v???y
o??o??o??

o??v [4]
o??v???y
o??vo??v

o??v? [5]
o??v???y
o??v?o??v?
```
And there we have our answer. From what I saw here, I've written down a few rules:
- If the barcode contains a `?`, it doesn't matter what the output sequence contains at that exact same position.
- If the barcode contains the same character as the output sequence, this still possibly is a valid pattern.
- If the output sequence contains an instruction (except a `?`) that doesn't match the barcode at that position, the pattern is invalid.
- For any `?` in the pattern, I will need to collect the instruction from the barcode for any occurrence. So if the first occurrence of the pattern contains a `?` that lines up with an `o` in the barcode, and the second occurrence of the pattern matches with a `v` at that position, my option list will be `ov`. Whenever that option list contains more than one explicit instruction, the pattern is invalid.
- In all other cases, the pattern is valid - meaning that the pattern never collides with the barcode on any occurrence.

I thought this would make sense to test a possible pattern without actually knowing how the pattern would look, or what options we have. Note that there are more valid patterns for a given length. This is also mentioned in the puzzle description ("one way to do this is with `bvbg`", or "such as `ovyvo`"). Calculating all possible options, even a single one, would take way more time than just validating if a pattern would be valid regardless of the actual instructions to give for all illegible colors in the barcode (although you can derive some of them by merging the pattern occurrences).

The next step was to create a function that would test these rules against a given sequence: `static bool isPossible(string barcode, string test, int patternLength)`. Because I've written out the logic first, that wasn't too hard.

Then, I wrote a loop, taking a substring of increasing length from the barcode itself, repeating it until it's long enough to match the barcode, truncate it to the barcode length, and feed it into my `isPossible()` function. As soon as I find a valid pattern, I add the length of it to the total `instructions` count.

I also added two optimizations right away. One is given in the puzzel description itself: if a barcode consists of `?` characters only, a so-called fully-illegible barcode, the required pattern length always is `1`. And the same goes for a barcode that only contains a single instruction, next to illegible colors. So we can bail out before the loop when this is the case. Much quicker. The second one is that I never loop until I match the barcode length with my output sequence, but always one character less. Because if my barcode is `8` characters long, and if a pattern of `7` doens't turn out to be valid, I know the pattern length will be `8` (and thus, the same as the full length of the barcode) and I don't have to actually test that. So I stop at `patternLength < barcode.Length` and add a `found` boolean, to catch this scenario.

I needed a few iterations to get all of this working perfect, but in the end it turned out to be very fast (`1.7 ms`) and it worked like a charm!

## Part 2

For the second part, I basically only had to remove a bit of code... the scenario of a single instruction pattern cannot occur, so I can drop that if-statement. By the way, functionally it isn't necessary for part 1 either, but I think it's a lot quicker to bail out early if I spot a single instruction pattern there. Also, I don't have to keep track of if I found a pattern, there always will be one, and I also don't have to account for no pattern (full barcode length). This means I only kept the pattern finding loop itself, which was the essence of the algorithm anyway.

Then, I changed reading all lines one by one to reading all text at once, followed by removing the line breaks. And that's all, now it reads the entire file as one barcode and finds the minimum length of the pattern required - without actually finding the pattern itself (which was actually what I feared would be part 2). It's rather quick too at around `29 ms` due to only testing the first length possible and not trying to find the actual pattern.