// ============================================================================
// NUMBER GUESSING GAME
// ============================================================================
// This program generates a random number within user-specified bounds and
// allows the player to guess repeatedly until they find the correct number.
// The program provides feedback on whether each guess is too high or too low.
// ============================================================================

Console.Write("Lower bound: ");
if (!int.TryParse(Console.ReadLine(), out int lower))
{
  Console.WriteLine("Invalid! Using default: 1");
  lower = 1;
}

Console.Write("Upper bound: ");
if (!int.TryParse(Console.ReadLine(), out int upper) || upper<=lower)
{
  Console.WriteLine("Invalid! Using default: 100");
  upper = 100;
}

// Generate random secret number: lower ≤ secret < upper
Random rnd = new();
int secret = rnd.Next(lower, upper);

int guess;
do
{
  Console.WriteLine("What is your guess?");
  // SAFE: Never crashes, loops on invalid input
  if (!int.TryParse(Console.ReadLine(), out guess))
  {
    Console.WriteLine("Enter a valid number!");
    continue;  // Skip to next iteration
  }

  // Compare against secret
  if (guess < secret)
    Console.WriteLine("It is too low!");
  else if (guess > secret)
    Console.WriteLine("It is too high!");
  // Correct guess → loop exits automatically

} while (guess != secret);

Console.WriteLine("You got it!");
Console.WriteLine($"Answer was: {secret}");  // Reveal secret
