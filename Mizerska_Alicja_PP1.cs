int guessCounter = 0;
int addGuess = 1;
Random random = new Random();
int chosenNumber = random.Next(1,101);
int playerGuess = 0;
int playerAttempt = 0;
List<string> allowedNumbers = ["1", "2", "3", "4", "5", "6", "7", "8", "9", "10", "11", "12", "13", "14", "15", "16", "17", "18", "19", "20", "21", "22", "23", "24", "25", "26", "27", "28", "29", "30", "31", "32", "33", "34", "35", "36", "37", "38", "39", "40", "41", "42", "43", "44", "45", "46", "47", "48", "49", "50", "51", "52", "53", "54", "55", "56", "57", "58", "59", "60", "61", "62", "63", "64", "65", "66", "67", "68", "69", "70", "71", "72", "73", "74", "75", "76", "77", "78", "79", "80", "81", "82", "83", "84", "85", "86", "87", "88", "89","90", "91", "92", "93", "94", "95", "96", "97", "98","99", "100"];
bool winCondition = false;


Console.WriteLine("Let's play \"Guess the Number\"!");

Console.WriteLine("Player, provide your name.");
string playerName = Console.ReadLine()!;
if (string.IsNullOrWhiteSpace(playerName))
{
    Console.WriteLine("Let's go with Player1");
    playerName = "Player1";
}


Console.WriteLine($"Guess my number, {playerName}! (Hint: It's somwhere between 1 and 100.)");

while (playerGuess !=chosenNumber)
while (true)
{
  
    Console.WriteLine("Enter your guess.");
    string input = Console.ReadLine()!;
    if (int.TryParse(input, out playerGuess)){

    
    
    
        playerAttempt++;
        if (playerGuess > chosenNumber)



        {
        if (playerGuess > chosenNumber - 20)
        {
            {
            Console.WriteLine ("The number is much lower.");
            guessCounter += addGuess;
            }
        }
        else
            {
                Console.WriteLine ("The number is lower.");
                guessCounter += addGuess;
            }
        }
        else if (playerGuess < chosenNumber)
        {
            if(playerGuess < chosenNumber + 20)
            Console.WriteLine("The number is higer.");
            guessCounter += addGuess;
        }
        else
        {
            Console.WriteLine("The number is higer.");
            guessCounter += addGuess;  
        }
        if (playerGuess == chosenNumber)
        {
            if(playerGuess > 6)
            {
            winCondition = true;
        }
            Console.WriteLine ($"You guessed correctly, {playerName}!");
            Console.WriteLine ($"It took you only {guessCounter} tries!");
        }
        if (playerGuess > 6)
        {
            winCondition = true;
        }
          switch (winCondition)
            {
                case true:
                    Console.WriteLine("You're really good at this!");
                    break;
                case false:
                    Console.WriteLine("Game over.");
                    break;
        }
    
    } else
        {
            Console.WriteLine("Wrong input.");
        }
}



