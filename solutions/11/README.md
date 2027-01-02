# Solutions to Day 11: Sprawling Warehouse

*For the puzzle description, see [Advent of Code 2026 - Day 11](https://adventofcode.com/2026/day/11).*

Here are my solutions to the puzzles of today. Written chronologically so you can follow both my code and line of thought.

## Part 1

The first part of today's puzzle was surprisingly straight forward. I've built an `Instruction` class that does the parsing and describes the instruction (values, operator type and condition), and can apply those to an incoming `acc` value via the function `Apply()`. Applying the given rules only takes a few lines of code: if the incoming value meets the condition, either carry out the addition or the subtraction, otherwise return the same value as it isn't altered by that instruction. Lastly, loop over the `2026` input once for every rule and we have our answer.

## Part 2

Oh well, but the second part was a whole different ballgame.. I think I rather quickly saw what I would need to do, but coming up with the right rules to apply that took quite a while!

So, the general idea I had (and I think the intended way of solving this puzzle):
- reverse both the list of instructions, as well as the operation of a single instruction;
- keep track of the ranges of location IDs instead of the individual values.

I first wrote a `Reverse()` function for a single value to test on the example input, and also to later use it as a test method to test my range function later on. Reversing the list of instructions is super easy, reversing the instruction itself not so much, and I did miss a few edge cases at first that made it a longer journey than needed (which of course, weren't present in the example).

When I could reverse a single instruction, I added a `Range` class with a `from` and `to` value and a `Reverse(Range acc)` function. The input always is a single range, like `80..200`, and the output is a `List<Range>` that actually could contain either one or two ranges. Because an unconditional instruction always changes the entire range and keeps it singular, while a conditional array could potentially split up a range into two: the part of the range that satisfies the condition, and the part that doesn't. And they behave differently, because the input of an instruction that doesn't meet the requirement (non-reversed) is carried over past the instruction untouched, so it should work the other way around as well.

Then, I just apply the rules to both the `from` and the `to` value, and split them up when needed. And it's that last part that is a bit difficult to 'see', so I wrote out the different scenarios I could think of. By the way, I named the input value `acc` and the result value when going forward too, but going in reverse I named the previous value of acc `prev` or `previousAcc`. Because when looking backwards, it's what came before the current `acc` value.

The first part of my notes, breaking down the ruleset:

```
Example range: 50..80 (mind, this is the newer value range, we're reversing)
Instruction: acc = acc + 100
Unconditional, so we can reverse the entire range
The reversal of that instruction is: prev = acc - 100
So the previous range is 50-100..80-100 = -50..-20
If you check this going forward again, it works, because acc = -50 + 100 = 50 and -20 + 100 = 80
Conclusion, generic reversed addition rule: prev = acc - value
(the value can be negative, but then it still works well)

Same range, now the subtract instruction: acc = 100 - acc
Mathematically this is interesting, as this rule stays the same in the other direction, no change needed
So: prev = 100 - acc, or prev = value - acc to make it more generic
So the previous range is 100-50..100-80 = 50..20 = 20..50
I sort the range in the right order after applying the rule (so I can merge them more easily later on)

That was the easy part, now what happens when there's a condition:

Instruction: acc = acc + 100 < 150
Acc range: 50..80
Applying the reversed instruction regardless of the condition gives: -50..-20
Now, all those values are less than 150, so the condition is satisfied
That means, that I can feed in the whole -50..-20 range and get 50..80 as the output, which matches the target
But we also need to check the 'original' (or newer chronologically, when not reversed) range!
50..80 does also (!) satisfy the condition, but that means that those values couldn't be fed in into this instruction,
as they would then have been transformed

Now let's look at that same instruction with a different range: 220..270
If we apply the instruction regardless of the condition, we get 220-100..270-100 = 120..170
This is interesting, because the previous range partially satisfies the condition
This means, that everything below 150 could've been fed in to get this output, but everything equal or above wouldn't be transformed
So, for example, if we send in an acc value of 170, the condition isn't satisfied, no addition, and the output value
still would be 170, but that's not in the 220..270 range and hence not possible
Thus, we can conclude that the 'previous' 120..149 range can be fed it to land withing the `220..270` target range
But the 150..170 range wouldn't be touched - even more, we can go all the way up to 270 to have the output fall in the correct range!

Let's go forward again to test this:
120..149 >>> "acc = acc + 100 < 150" >>> 220..249 (because the condition applies, +100 is being added)
150..270 >>> "acc = acc + 100 < 150" >>> 150..270 (the condition doesn't apply, range left untouched)

Now in this case the output ranges actually overlap, but that isn't the case for every instruction and range
After running all ranges through a single instruction, I need to merge them again to keep the range collection small
and to avoid counting duplicates in the end (or doing duplicate computations along the way)

(...)
```

When I finished this exercise, mostly on paper, I landed on the following set of rules:
- The add rule reversed becomes `prev = acc - value`
- The subtract rule reversed becomes (or actually stays) `prev = value - acc`
- When the instruction is unconditional, always transform the entire `acc` range and return `prev` as a whole
- When the instruction is conditional, check both the `acc` and `prev` range against the condition
- If the `prev` range completely satisfied the condition, transform and keep the entire `prev` range
- Else if the `prev` range partially satisfied the condition, split up the range to keep the part that did
- `prev.from..conditionalValue-1` for the `<` operator and `conditionalValue+1..prev.to` for the `>` operator
- If the `acc` range doesn't satisfy the condition at all, that range stays (the same)
- Else if the `acc` range partially satisfies the condition, keep the part that doesn't (this is carried over past the instruction)
- `conditionalValue..acc.to` for the `<` opreator and `acc.from..conditionalValue` for the `>` operator

Looking back, it's quite easy to summarize: **add every section of the `prev` range that satisfies the condition, and keep every section of the `acc` range that doesn't satisfy the condition**. But looking backwards over a condition that applies upfront messed up my mind a bit when working on it, so it took a while to see this.

Now we've got this cleared, it's a matter of looping over the instructions, creating a new set of ranges each time, and compacting them by merging the ranges (because the individual ranges produce different overlapping ranges for the previous instruction).

Lastly, we just count the size of each range and add that to my answer!

### Optimization - from 260 ms to 62 ms

I didn't understand why this solution took so long, as the calculations are quite straight forward and the solution space isn't _that_ big using the ranges approach. I tried a few things to see what the issue was, and landed on the fact that I created new collection objects and new `Range` objects for each instruction. Also, I recreated temporary list objects in each loop as well. To fix this I changed the following:
- removed the custom `Range` class and used a `(long from, long to)` tuple instead;
- changed my `Reverse()` function from returning a new list to insert directly into a given existing list (as a parameter);
- moved the declaration of my `newRangeList` object outside of the loop and reused it for each instruction;
- swapped the `locationIdRanges` and `newRangeList` for each run to reuse their memory across iterations;
- moved the merge logic into the loop to do an in-place sort and in-place merge (same logic).

This saves _a lot_ of object allocations and resulted in a much faster runtime (4x faster!), with the exact same algorithm and logic.

### No more sorting and only one merge range when applicable - from 62 ms to 20 ms

I had another look at my solution to see if I could make it even faster. First of all, I simplified my if-statements in the `Reverse()` function, and then I started printing out all the ranges per instruction, per round, and before as well as after both sorting and merging. I learned that sorting was the heaviest part of the algorithm, and I also saw that I always have two groups of ranges: the ones where the condition applied, and the ones that where carried over past an instruction because they didn't satisfy the condition. So I changed a few things:
- in `Reverse()` (instruction) I store transformed ranges separately from untouched ranges;
- if my range list expanded in size, only then I have to 'fix' order and overlapping ranges, otherwise the whole list of ranges transformed with the same delta;
- instead of sorting, I check if any of these lists (new and old ranges) are in reverse order (because that's the only thing that can happen, the range list getting reverted because of a subtract or minus add operation) and reverse them back so they are ascending again;
- I check which list needs to go after which (first new then old, or the order way around) to preserve the correct order;
- I only check if I need to merge the last range of the first list with the first range of the second list, as they are possibly overlapping across the conditional value, but if they aren't, I assume the lists are in order and no other range is overlapping.

This all felt a bit risky and certainly less sturdy than my previous solution, but it turns out to be working fine, and I could completely drop the entire sort and merge algorithm that goes over all ranges each time I hit a conditional instruction. I even do not test for the entire range list to be in reverse anymore, I just check the first two items and assume it tells me if an entire list is ascending or descending - which always turns out to be true due to the characteristics of the instructions (only additions and subtractions).

_I did some analysis on this solution and it turns out it leaves quite a number of adjacent ranges that could've been merged ideally, dropping down the number of `instruction.Reverse()` calls, but when I do start merging them, the performance gets worse - so it seems to be an acceptable penalty of only merging overlapping ranges and not adjacent ranges._