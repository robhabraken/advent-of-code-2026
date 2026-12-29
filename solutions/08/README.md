# Solutions to Day 8: Word Pass

*For the puzzle description, see [Advent of Code 2026 - Day 8](https://adventofcode.com/2026/day/8).*

Here are my solutions to the puzzles of today. Written chronologically so you can follow both my code and line of thought.

## Part 1

So, the first part actually was super easy and straight forward, just build the loop as described in the puzzle description. I've built a small helper function named `reverse()` to reverse a given string. Then, just take a substring of the current 'seed' based on the given rules (start position dertermined by iteration counter, as well as the length), reverse it, and attached it to the seed. When our seed it long enough to retreive the password from is we can stop and take the substring as indicated by the puzzle input.

## Part 2

So where the first part is a warm up to get a feeling for the way the seed is being built up, the second part wouldn't work by actually doing string concatenations. Didn't even try. But in a way, part 1 was helpful to serve as a unit test for testing my part 2 algorithm in a smaller scale, verifying it worked correctly before going into the terority of one hundred trillion and beyond...

I started writing down the first few seed transformations by hand so I could try and find a pattern:
```
initial seed: abcde

steps:
- abcdea
- abcdeacb
- abcdeacbedc
- abcdeacbedccaed
- abcdeacbedccaedebcae
```
Then, I decided I needed to know where a given _character_ from the initial seed ended up in terms of different positions per step count. As I quickly saw that there are only just a few different possibilities in characters, it's actually the position of them going forward that matters. I wrote this in my notes:
```
step: index > seed length + toindex
1: 0 > 5+0 = 5
2: 1 > 6+1 + (0) = 7
   2 > 6+2 + (-2) = 6
3: 2 > 8+2 + (0) = 10
   3 > 8+3 + (-2) = 9
   4 > 8+4 + (-4) = 8
4: 3 > 11+3 + (0) = 14
   4 > 11+4 + (-2) = 13
   5 > 11+5 + (-4) = 12
   6 > 11+6 + (-6) = 11
5: 4 > 15+4 + (0) = 19
   5 > 15+5 + (-2) = 18
   6 > 15+6 + (-4) = 17
   7 > 15+7 + (-6) = 16 
   8 > 15+8 + (-8) = 15 
```
So, for the first step, the character from index 0 ends up at index 5. Then, for the second step, the character at index 1 ends up at position 7 and that at index 2 initially ends up at position index 6. If I write down my seed length from the step before that, and the _original_ position index of that character (two things I know and can derive), and then on the other end of the equation the position where I _saw_ the character ended up, I could fill in the missing value (between the brackets) that would make the equation correct. That's what I did in the list above.

From that, I could derive that:
```
new position = previous seed length + original index + (length correction)
```
I named that value between brackets the 'length correction'. As you can clearly see in the list above, the 'length correction' always follows the same pattern, it starts at `0` and goes negative with steps of `2`, and it (logically) ends with the value that completely cancels out the index position before reversal. In other words, this is the formula for reversing the elements of the new section that's being added. So we could say that the `length correction = 0 - (position * 2)`. That makes the first character of the new section at `0` end up at `0 - (0 * 2) = 0`, and the second character at index `1` ends up at `0 - (1 * 2) = -2` et cetera. So that formula works. But we still have an offset, because that position of the new section starts with a `0` on each step, but we can derive that from our step count as well, because we are always taking the substring starting at the position that equals the step count as described in the puzzle. Thing is though, the step count is not zero-based and my indexes are.. so as you can see in the list above, the 'position' to work with always is the original index minus current step count minus one. An example: current step count `4` means starting at index `4 - 1 = 3` (to correct for zero based); the character at original index `4` in my original seed is an `e`, so on the fourth step it's position would be `position = originalIndex - startPosition = 4 - 3 = 1`. And thus my length correction would be `0 - (1 * 2) = -2` and that's correct. To simplify the start position we can say that that is `steps - 1`. So `position = originalIndex - startPosition` becomes `position = originalIndex - (steps - 1)` and if we just name that original index `index` and insert it into the length correction formula: `0 - ((index - (steps - 1)) * 2)`.

Now back at the number left to that, the seed length of the previous seed value plus my original index.. I spotted something else there: if you strip away the _initial_ seed length (5 in this case), that length grows with `0`, `+1`, `+2`, `+3`, `+4` etc per step count. That made me think about the _factorial_ operation in math, but with addition instead of multiplication. I looked it up, and learned that that is called the _triangular number formula_, which is calculated by doing `(n*(n + 1)) / 2`. So for `4`, that would be `(4*(4+1)) / 2 = 4 * 5 / 2 = 20 / 2 = 10`, and that checks out because `4 + 3 + 2 + 1 = 10`. And here, `n` is equal to `steps - 1` (because we have a zero based index and at the first step, the new position is `0` plus the original seed length). So for the n<sup>th</sup> step, I can now calculate the offset from the original seed length using this triangular formula.

My original formula phrased like this:
```
new position = previous seed length + original index + length correction for reversal
```
then actually becomes this when I split the 'previous' seed length (the seed length from the step before the current step) into the original seed length and the triangular formula:
```
new position = original seed length + triangular(steps - 1) + original index + length correction for reversal
```
Now let's fill in the formulas I derived from the steps above (where index is the index of a character in the initial seed):
```
new position = original seed length + (((steps - 1) * ((steps - 1) + 1)) / 2) + index + (0 - ((index - (steps - 1)) * 2))
```
or, with a bit more code-like variables and leaving out a few unnecessary brackets:
```
iNew = seed.Length + ((steps - 1) * steps) / 2 + index + 0 - ((index - (steps - 1)) * 2)
```
Which I then can further simplify by leaving out the 0 that now becomes redundant in this context:
```
iNew = seed.Length + ((steps - 1) * steps) / 2 + index - ((index - (steps - 1)) * 2)
```
Now let's simplify that last part in a few steps:
```
index - ((index - (steps - 1)) * 2)
index - ((index - steps + 1) * 2)
index - ((2 * index) - (2 * steps) + 2)
index - (2 * index) + (2 * steps) + 2
steps * 2 - index - 2
```
So the complete formula now is:
```
iNew = seed.Length + ((steps - 1) * steps) / 2 + steps * 2 - index - 2
```
..and I have a clean formula that tells me exactly at which position a character lands at which step!

Let's test my formula. The original seed of the example being `abcde` where `e` is at position `4`. Now let's try to find the position of that `e` after the _fourth_ step. In the list above I can see that I wrote down that `4 > 11+4 + (-2) = 13` and I also can count to the last position of the `e` in the seeds I wrote out manually: `abcdeacbedccaed` and there it's also on the index `13`. Let's fill in the formula:
```
iNew = seed.Length + ((steps - 1) * steps) / 2 + steps * 2 - index - 2 =
                 5 + ((    4 - 1) *     4) / 2 +     4 * 2 -     4 - 2 =
                 5 + (3 * 4 / 2) + (4 * 2) - 4 - 2 = 5 + 6 + 8 - 4 - 2 = 13
```

Bingo! Now we're halfway... we 'only' need to 'reverse' the formula to know what the original index was looking back from iNew based on the step count. So let's say we have a certain index we would like to know what character lives at that position in the seed trillions from here, I want to feed in that index (actually _iNew_), and I also _know_ my original seed length. But there are still two unknown variables, so we can't directly solve the equation with algebra, but we can find the lowest value for step that would be true.

For my example that means that:
```
iNew = seed.Length + ((steps - 1) * steps) / 2 + steps * 2 - index - 2
13 = 5 + ((steps - 1) * steps) / 2 + steps * 2 - index - 2
13 - 5 = ((steps - 1) * steps) / 2 + steps * 2 - index - 2
8 = ((steps - 1) * steps) / 2 + steps * 2 - index - 2
```
So let's call `8` the `delta` which is actually is the additional seed length past the original seed.

Up until this point I figured out everything myself, but at this stage I needed to do some math Googling again.. I found 'quadratic equation solving' that uses the length / boundary condition to estimate which step falls in the required range and came up with the following formula and line of code based on what I found online:
```
    var step = (long)((Math.Sqrt(delta * 8 + 1) + 1) / 2);
```

This is perfect, as I can now feed that step back into my original formula:
```
    var triangular = ((step - 1) * step) / 2;
    return seed.Length + triangular + step * 2 - index - 2;
```
In this case, `index` is the larger index I put in, which finds me lower 'previous' index I was looking for. But this only works for smaller numbers. For larger ranges I found out I needed to repeat this calculation (wrapped in my `previousIndex()` function) to trace back all the way into my original seed length index range:
```
    while (index >= seed.Length)
        index = previousIndex(index);
```
And that's it, with a few large steps I can compute back what the original index was coming from a given index further down the seeding process. So instead of calculating the new position of a character, that new position led me to the index of where it 'borrowed' the character from. And once I'm in the original seed range, I can get the `char` at that position and concat that to my password.

A very educational puzzle again, and I did need to dome some research, but I'm proud I saw the solution approach myself and also came up with the forward going formula the solution is based on in the end.
