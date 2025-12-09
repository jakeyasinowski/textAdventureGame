using System;
using System.Security.Authentication;
using System.Xml;

class TextAdventure
{
    // Declaring variables
    static string playerName;
    static int playerHealth = 100;
    static bool hasKey = false;
    static bool hasTorch = false;
    static bool hasSword = false;
    static bool treasureFound = false;
    static string[] inventory = new string[3];
    static int itemCount = 0;
    static int userInput;
    static string userChoice;
    static int playerScene = 0;
    static bool ouch = false;

    static void Main(string[] args)
    {
        // While loop to loop though text adventure game
        while (true)
        {
            Console.Clear();
            StartGame(); // Calls introduction menu function
        }
        static void StartGame() // Introduction to text adventure game
        {
            // Resets all variables
            playerHealth = 100;
            hasKey = false;
            hasTorch = false;
            hasSword = false;
            treasureFound = false;
            Array.Clear(inventory, 0, inventory.Length);
            itemCount = 0;
            playerScene = 0;
            ouch = false;

            Console.Clear();

            // Asks for player name before giving them the option to read the instructions
            Console.WriteLine("Hello! Before we begin, what is your name?");
            playerName = Console.ReadLine();
            Console.Write($"Hello {playerName}! Welcome to my text adventure game, would you like the read the instructions for how to play before we begin?\n(y/n): ");
            while (true)
            {
                userChoice = Console.ReadLine().ToLower();
                if (userChoice == "y")
                {
                    // Instructions
                    Console.WriteLine("The rules for this game are simple. when the game asks you to make a choice,\nRespond with whatever number the corresponding choice that you want to pick has next to it.");
                    Console.WriteLine("Also, you can type in the letter \"s\" at any point to display player stats such as health and your inventory.");
                    Console.WriteLine($"You can also type the letter \"l\" at any point to export the players stats to a file called {playerName}.txt");
                    Console.WriteLine("Press any key to begin the game.");
                    Console.ReadKey();
                    Scene1_Beach();
                }
                else if (userChoice == "n")
                {
                    Console.WriteLine("Press any key to begin the game.");
                    Console.ReadKey();
                    Scene1_Beach();
                }
                else
                {
                    Console.WriteLine("This is not a valid response, input a y or an n this time.");
                    Console.Write("y or n?: ");
                }
            }
        }

        static void UserInputVerifier() // Detects if user input is a valid integer, as well as if the player wants to go to the stats menu
        {
            while (true)
            {
                userChoice = Console.ReadLine().ToLower();
                if (int.TryParse(userChoice, out userInput))
                {
                    if (userInput < 3 && userInput > 0)
                    {
                        return;
                    }
                    else
                    {
                        Console.WriteLine("Invalid input, please enter a valid input.");
                    }
                }
                else
                {
                    if (userChoice == "s")
                    {
                        DisplayStatus();
                    }
                    else if (userChoice == "l")
                    {
                        string filePath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), $"{playerName}.txt"); // Moves file path to users documents folder

                        using (StreamWriter writer = new StreamWriter(filePath, append: true)) // Creates playerName.txt file
                        {
                            // create string with status variables in CSV format
                            string csvLine = $"{playerHealth},{hasKey},{hasTorch},{hasSword},{treasureFound}";

                            // Loop only up to itemCount
                            for (int i = 0; i < itemCount; i++)
                            {
                                csvLine += $",{inventory[i]}";
                            }

                            writer.WriteLine(csvLine); 
                        }

                        Console.WriteLine("Status logged successfully.");
                        Console.WriteLine("Press any key to return to the game.");
                        Console.ReadKey();

                        // Switch statment to bring user back to the scene they were at previously
                        switch (playerScene)
                        {
                            case 1:
                                Scene1_Beach();
                                break;

                            case 2:
                                Scene2_Jungle();
                                break;

                            case 3:
                                Scene2_BeachSearch();
                                break;

                            case 4:
                                Scene3_Escape();
                                break;

                            case 5:
                                Scene3_Fight();
                                break;

                            case 6:
                                Scene3_BeachSearch();
                                break;

                            case 7:
                                Scene4_Cave();
                                break;

                            case 8:
                                Scene5_CaveLeft();
                                break;

                            case 9:
                                Scene5_CaveRight();
                                break;

                            default:
                                Console.WriteLine("This is not a valid scene");
                                break;
                        }

                    }
                    else
                    {
                        Console.WriteLine("Invalid input, please enter a valid input.");
                    }
                }
            }

        }

        static void DisplayStatus() // Displays player statistics
        {
            // Displays player statistics to the player
            Console.WriteLine("===== Player Stats =====");
            Console.WriteLine($"Player Health: {playerHealth}");

            // if statement to check if inventory is empty
            if (itemCount > 0)
            {
                Console.Write($"Inventory: ");
                Console.Write(string.Join(", ", inventory));
                Console.WriteLine("\n========================");
                Console.WriteLine("Press any key to return to the game.");
                Console.ReadKey();

                // Switch statment to bring user back to the scene they were at previously
                switch (playerScene)
                {
                    case 1:
                        Scene1_Beach();
                        break;

                    case 2:
                        Scene2_Jungle();
                        break;

                    case 3:
                        Scene2_BeachSearch();
                        break;

                    case 4:
                        Scene3_Escape();
                        break;

                    case 5:
                        Scene3_Fight();
                        break;

                    case 6:
                        Scene3_BeachSearch();
                        break;

                    case 7:
                        Scene4_Cave();
                        break;

                    case 8:
                        Scene5_CaveLeft();
                        break;

                    case 9:
                        Scene5_CaveRight();
                        break;

                    default:
                        Console.WriteLine("This is not a valid scene");
                        break;
                }
            }
            else
            {
                Console.WriteLine("Inventory: Empty");
                Console.WriteLine("Press any key to return to the game.");
                Console.ReadKey();

                // Switch statment to bring user back to the scene they were at previously
                switch (playerScene)
                {
                    case 1:
                        Scene1_Beach();
                        break;

                    case 2:
                        Scene2_Jungle();
                        break;

                    case 3:
                        Scene2_BeachSearch();
                        break;

                    case 4:
                        Scene3_Escape();
                        break;

                    case 5:
                        Scene3_Fight();
                        break;

                    case 6:
                        Scene3_BeachSearch();
                        break;

                    case 7:
                        Scene4_Cave();
                        break;

                    case 8:
                        Scene5_CaveLeft();
                        break;

                    case 9:
                        Scene5_CaveRight();
                        break;

                    default:
                        Console.WriteLine("This is not a valid scene");
                        break;
                }
            }
        }

        static void Scene1_Beach() // Brings player to the first scene in the game
        {
            playerScene = 1;

            // Clears console and shows the start of the story and the options the player has
            Console.Clear();
            Console.WriteLine("You wake up on a beach, with no idea how you go there.");
            Console.WriteLine("You look around you, and see a jungle in the distance.");
            Console.Write("\nYou can either: \n1. Explore the forest \n2. Search the beach \nWhat do you choose?: ");
            UserInputVerifier();

            // if statement to determine what option the player chose 
            if (userInput == 1)
                Scene2_Jungle();
            else if (userInput == 2)
                Scene2_BeachSearch();
            else
                Scene1_Beach();
        }

        static void Scene2_Jungle()
        {
            playerScene = 2;

            // Clears console and shows player the next scene in the game
            Console.Clear();
            Console.WriteLine("You begin slowly walking to the jungle.");
            Console.WriteLine("After some time you manage to reach the jungle and begin exploring");
            Console.WriteLine("After what feels like hours, you come across an anaconda! what will you do?");
            Console.WriteLine("1. Run away\n2. Try and fight it");
            UserInputVerifier();

            if (userInput == 1)
                Scene3_Escape();
            else if (userInput == 2)
                Scene3_Fight();
            else
                Scene2_Jungle();
        }

        static void Scene2_BeachSearch()
        {
            playerScene = 3;
            hasSword = true;
            inventory[0] = "Sword";
            itemCount++;


            // Clears console and shows the user the next scene in the game
            Console.Clear();
            Console.WriteLine("You decide to search to beach to see if you can find any valuables,");
            Console.WriteLine("After some searching you find a sword!");
            Console.WriteLine("Now you can either");
            Console.WriteLine("1. Go Explore the Jungle \n2. Continue Searching the beach \nWhat will you choose?");
            UserInputVerifier();

            if (userInput == 1)
                Scene2_Jungle();
            else if (userInput == 2)
                Scene3_BeachSearch();
            else
                Scene2_BeachSearch();
        }

        static void Scene3_Escape()
        {
            playerScene = 4;

            // Clears console and shows the user the next scene in the game
            Console.Clear();
            Console.WriteLine("You decide to try and run away from the anaconda");
            Console.WriteLine("After some time, the anaconda goes out of your sight");
            Console.WriteLine("You look up, and you see a cave in front of you");
            Console.WriteLine("You can either: \n1. Enter the cave\n2. Try and make your way back to the beach");
            UserInputVerifier();

            if (userInput == 1)
            {
                Scene4_Cave();
            }
            else if (userInput == 2)
            {
                Scene4_Lost();
            }
        }

        static void Scene3_Fight()
        {
            playerScene = 5;

            // Clears console and shows the user the next scene in the game
            Console.Clear();
            if (hasSword)
            {
                // Gives player torch
                hasTorch = true;
                inventory[1] = "Torch";
                itemCount++;

                // Displays next scene in the story
                Console.WriteLine("You decide to fight the anaconda!");
                Console.WriteLine("With your sword in hand, you easily take it down");
                Console.WriteLine("After slaying the anaconda, you notice a lit torch on a post nearby.");
                Console.WriteLine("You decide to take it with you when you leave, in case you need it");
                Console.WriteLine("After exploring the jungle some more, you come across a cave!");
                Console.WriteLine("You now have 2 options:\n1. Explore the cave\n2. Try and make your way back to the beach");
                UserInputVerifier();

                if (userInput == 1)
                    Scene4_Cave();
                else if (userInput == 2)
                    Scene4_Lost();
                else
                    Scene3_Fight();


            }
            else
            {
                playerHealth -= 50;
                Console.WriteLine("You decide to fight the anaconda!");
                Console.WriteLine("With no weapon in hand, you try and punch it as hard as you can.");
                Console.WriteLine("The anaconda however, is unfazed.");
                Console.WriteLine("The anaconda begins attacking you!");
                Console.WriteLine("You lose 50 health");
                Console.WriteLine("You have two options:\n1. Run away \n2. Keep fighting");
                Console.WriteLine("What will you do?");
                UserInputVerifier();

                if (userInput == 1)
                    Scene3_Escape();
                else if (userInput == 2)
                    Scene4_FightLose();
                else
                    Scene3_Fight();
            }
        }

        static void Scene3_BeachSearch()
        {
            playerScene = 6;
            playerHealth -= 50;

            // Clears console and shows the user the next scene in the game
            Console.Clear();
            Console.WriteLine("You decide to continue searching the beach.");
            Console.WriteLine("While search you spot an old boat in the distance.");
            Console.WriteLine("While making you're way to it you accidentally step on some broken glass!");
            Console.WriteLine("You lose 50 health");
            Console.WriteLine("You now have 2 options: \n1. Try and paddle into the ocean on the old boat \n2. Go back and explore the jungle you saw earlier");
            Console.WriteLine("What will you do?");
            UserInputVerifier();

            if (userInput == 1)
                Scene4_Sunk();
            else if (userInput == 2)
                Scene2_Jungle();
            else
                Scene3_BeachSearch();
        }

        static void Scene4_Cave()
        {
            Console.Clear();

            // If statement to check if the player has already been here
            if (playerScene == 8 || playerScene == 9)
            {
                Console.WriteLine("You go back to where you were");
                Console.WriteLine("Do you: \n1. Go left \n2. Go right");
                UserInputVerifier();

                if (userInput == 1)
                    Scene5_CaveLeft();
                else if (userInput == 2)
                    Scene5_CaveRight();
                else
                    Scene4_Cave();
            }
            else
            {
                // if statement to check if the player has a torch
                if (hasTorch)
                {
                    playerScene = 7;
                    Console.WriteLine("You enter the cave");
                    Console.WriteLine("Using your torch, you easily navigate the cave");
                    Console.WriteLine("You eventually find yourself having to choose between 2 paths, do you: \n1. Go on the left path \n2. Go on the right path");
                    Console.WriteLine("What do you choose?");
                    UserInputVerifier();

                    if (userInput == 1)
                        Scene5_CaveLeft();
                    else if (userInput == 2)
                        Scene5_CaveRight();
                }
                else
                {
                    Console.WriteLine("You enter the cave");
                    Console.WriteLine("Without a light to guide you, you quickly get lost in the cave");
                    Console.WriteLine("You find yourself wandering around aimlessly without any idea where you are");
                    GameOver();
                }
            }
        }

        static void Scene5_CaveLeft()
        {
            playerScene = 8;

            // Clears console and shows the user the next scene in the game
            Console.Clear();
            if (hasKey)
            {
                treasureFound = true;
                Console.WriteLine("You open the door, and find a huge pile of treasure behind it!");
                GameOver();
            }
            else
            {
                Console.WriteLine("You go left, and find a door thats locked with a key");
                Console.WriteLine("Press any key to go back");
                Console.ReadKey();
                Scene4_Cave();
            }
        }

        static void Scene5_CaveRight()
        {
            // Clears console and shows the user the next scene in the game
            Console.Clear();

            // If statement to check if player has been here before
            if (hasKey)
            {
                playerScene = 9;
                Console.WriteLine("You go back to where you found the key");
                Console.WriteLine("You find nothing");
                Console.WriteLine("You can either: \n1. Go back \n 2. Go deeper into the cave");
                UserInputVerifier();

                if (userInput == 1)
                    Scene4_Cave();
                else if (userInput == 2)
                    Scene6_CaveRightDeep();
                else
                    Scene5_CaveRight();
            }
            else 
            {
                hasKey = true;
                itemCount++;
                inventory[2] = "Key";
                Console.WriteLine("You decide to go right.");
                Console.WriteLine("You look around, and eventually find a key!");
                Console.WriteLine("You have 2 options, you can either: \n1. Go back to where you were \n2. Go deeper into the cave");
                UserInputVerifier();

                if (userInput == 1)
                    Scene4_Cave();
                else if (userInput == 2)
                    Scene6_CaveRightDeep();
                else
                    Scene5_CaveRight();
            }

        }

        static void Scene6_CaveRightDeep()
        {
            if (ouch)
            {
                playerHealth -= 50;
                Console.WriteLine("You decide to go back to where you tripped");
                Console.WriteLine("You accidentally trip on the same rock");
                Console.WriteLine("You lose 50 health");
                if (playerHealth <= 0)
                    GameOver();
                else
                    GameOver();
            }
            else
            {
                ouch = true;
                playerHealth -= 50;
                Console.WriteLine("You decide to go deeper into the cave.");
                Console.WriteLine("You trip on a rock and hit your head on the ground");
                Console.WriteLine("You lose 50 health");
                
                if (playerHealth <= 0)
                    GameOver();
                else
                {
                    Console.WriteLine("\nPress any key to go back.");
                    Console.ReadKey();
                    Scene4_Cave();
                }
            }
        }

        static void Scene4_Lost()
        {
            // Clears console and shows the user the next scene in the game
            Console.Clear();
            Console.WriteLine("You try and make your way back to the beach");
            Console.WriteLine("You quickly realize that you have no idea how to get back");
            Console.WriteLine("You wander around the jungle for days, until you eventually die of exhaustion");
            GameOver();
        }

        static void Scene4_FightLose()
        {
            // Clears console and shows the user the next scene in the game
            Console.Clear();
            Console.WriteLine("You continue to try and fight the anaconda");
            Console.WriteLine("However, it quickly overpowers you, and squeezes you until you pass out");
            GameOver();
        }

        static void Scene4_Sunk()
        {
            // Clears console and shows the user the next scene in the game
            Console.Clear();
            Console.WriteLine("You try and escape the island with the boat");
            Console.WriteLine("You continue sailing until nighttime");
            Console.WriteLine("After some time, you notice that your boat is filling with water!");
            Console.WriteLine("The boat quickly sinks, and you sink with it.");
            GameOver();
        }

        static void GameOver()
        {
            // If statement to check if the player has won the game
            if (treasureFound)
            {
                Console.WriteLine("\nYou won!");
                Console.WriteLine("Do you want to play again? (y/n)");

                while (true)
                {
                    userChoice = Console.ReadLine().ToLower();

                    if (userChoice == "y")
                        StartGame();
                    else if (userChoice == "n")
                        Environment.Exit(0);
                    else
                        Console.WriteLine("This is not a valid input! put a y or an n this time");
                }
            }
            else
            {
                Console.WriteLine("\nYou lost.");
                Console.WriteLine("Do you want to play again? (y/n)");

                while (true)
                {
                    userChoice = Console.ReadLine().ToLower();

                    if (userChoice == "y")
                        StartGame();
                    else if (userChoice == "n")
                        Environment.Exit(0);
                    else
                        Console.WriteLine("This is not a valid input! put a y or an n this time");
                }
            }
        }
    }
}