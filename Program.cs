List <int> scoreBoard = new List<int>();
int rollCount = 0;

Console.WriteLine("********************************");
Console.WriteLine("*** Welcome to the Dice Game ***");

bool repeat= true;
do {
  Console.WriteLine("\n Press 'r'and hit 'Enter' to roll the dices or hit 's' to exit the game.");
  String userIn = Console.ReadLine();
  char pressed;
  try {
    pressed = Convert.ToChar(userIn);
    }
  catch (Exception e){
    Console.WriteLine("Not the expected input. Exiting the Game...");
    break;
  }

  if (pressed =='r'){
     Console.WriteLine("Starting the Game...");
     rollCount++;

     int bonus = 0;
     Random dice = new Random();  

     int roll1 = dice.Next(1,7);
     int roll2 = dice.Next(1,7);
     int roll3 = dice.Next(1,7);

     Console.WriteLine($"The first roll gives {roll1}\n and the second roll give {roll2}\n and the third gives {roll3}");

     if ((roll1==roll2) || (roll2==roll3) || (roll3==roll1)){
       if ((roll1==roll2) && (roll2==roll3)){
         Console.WriteLine("\nFantastic! You have rolled a triple. You earn a bonus of 3 points");
         bonus = 3;
       }
       else{
         Console.WriteLine("\nBy Golly! You have rolled a double. You earn a bonus of 2 points.");
         bonus = 2;
       }
     }
     
     int perRollSum = roll1+roll2+roll3+bonus;
     
      Console.WriteLine($"Roll {rollCount} total is \t {perRollSum} !");
      scoreBoard.Add(perRollSum);

  } 
  else{
    repeat = false;
  }
}while (repeat);

//Find the maximum score from all rolls
int maxScore = 0;
foreach (int e in scoreBoard){
  if (e>maxScore){
    maxScore=e;
  }
  else continue;
}
Console.WriteLine("***********************************");
Console.WriteLine("******** Score Report ************");
Console.WriteLine($"You had {rollCount} runs");
Console.WriteLine($"Your highest score is {maxScore}");
Console.WriteLine("***********************************");

Console.WriteLine("Exiting the Game.\n GoodBye!");

