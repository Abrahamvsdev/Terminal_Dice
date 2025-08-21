Random rng = Random.Shared;

Console.WriteLine("Do you want to play? (Y/N)");
if (WantsToPlay())
{
    StartGame();
}

bool WantsToPlay()
{
    string input = Console.ReadLine() ?? string.Empty;
    return input.ToLower() == "y";
}

void StartGame()
{
    var continuePlaying = true;

    while (continuePlaying)
    {
        var threshold = GenerateThreshold();
        var diceRoll = RollTheDice();

        Console.WriteLine($"Roll higher than {threshold} to win!");
        Console.WriteLine($"You rolled: {diceRoll}");
        Console.WriteLine(EvaluateResult(diceRoll, threshold));
        Console.WriteLine("\nPlay again? (Y/N)");

        continuePlaying = WantsToPlay();
    }
}

int GenerateThreshold()
{
    return rng.Next(1, 7); 
}

int RollTheDice()
{
    return rng.Next(1, 7);
}

string EvaluateResult(int diceRoll, int threshold)
{
    if (diceRoll > threshold)
    {
        return "Victory!";
    }
    return "Defeat!";
}