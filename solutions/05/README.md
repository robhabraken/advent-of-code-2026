# Solutions to Day 5: Rhythmic Factory

*For the puzzle description, see [Advent of Code 2026 - Day 5](https://adventofcode.com/2026/day/5).*

Here are my solutions to the puzzles of today. Written chronologically so you can follow both my code and line of thought.

## Part 1

I like to start these kind of puzzles by first building the functions to implement the operators so I can later on, when designing the algorithm itself, easily just use those functions as operators to, in this case, 'push the buttons':
- `[A]` is described like appending the value, which would literally require something like `int.Parse($"{value}{button}");`, but because `A` always is an integer value under `10`, it effectively boils down to multiplying the current value with factor `10` and adding `A` to that. Doing `value * 10 + button` is vastly more efficient too (and cleaner code I think).
- `[*A]` and `[/A]` are simply multiplying and division operators.
- The `[A->B]` replace is a bit more difficult as solving it with math requires quite a bit of logic, so I chose sticking to the simpler and more readable approach of converting it to a string, and string replacing the given digits as chars.
- The same goes for `[oct]`, as bit shifting would be super fast, but complex and hard to read. So here I also opted for using the built in `Convert.ToString(value, 8)` to produce the octal representation and parse it back to an integer value.
- I initially implemented `[bksp]` converting the integer value to a string `$"{value}"` and then taking a substring of `length - 1` and then parsing it back to an integer. But then it occured to me that removing the last digit of an integer value actually is the same as dividing the value by `10`. Integer values are automatically rounded down. So the descriptions are a bit more vague and sound more complex than what it actually is: `value / 10` simply does the trick.

Then, I've implemented the `press()` function that recognizes each button and forwards the required values to the corresponding functions, so I can simply call `press()` on every button regardless of its type.

Initially, I started with using recursion for part 1, simply pressing all buttons and collection the resulting values, and then for each button pressed, I tried all buttons again, and again. That obviously gave me the right answer straight away, but isn't scalable at all - it fails for part 2 (or takes way too long).

So I started looking for a cleaner and faster alternative approach. I did a few quick tests to try and detect patterns, and another one to see if one could compute possible outcomes using equations. Both seemed impossible, but inspired me to find the more elegant and way faster solution in the end.

## Part 2

The `9999` display cap turned out to be my number one clue in finding the solution. It suddenly appeared to me that instead of trying all possible button combinations, per definition there are no more than 9999 required combinations. So what if I would loop over the number of results instead of possible button presses? Well, that's not possible given the fact that you can't (easily) solve equations to find if it's possible to reach a certain number with the given buttons, but it inspired me to limit the search and pivot the search axis.

What I landed on was this:
- instead of using recursion, I wrote a loop that pushed all buttons on every number _I already found up until now_. Starting with `0`.
- when a button press doesn't give us a _new_ number (value) we didn't already find, I can safely ignore that output (we don't need multiple paths to the same value).
- when pressing any of the available buttons on any of the values found doesn't give us a _new_ number at all anymore, we can stop.

This method obviously is way faster, as we iterate over values and only need to test 9 buttons (in my case) for each value we found up until now, instead of endlessly looping over all possible button combinations.

When this worked flawlessly, I updated my part 1 solution, removing the `9999` cap and the detection if there are no new values, and simply looping over the button presses 3 times.