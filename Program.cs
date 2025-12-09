using System;
using System.IO;

class LostTreasureGame
{
    // Global game state
    static string playerName;
    static int playerHealth = 100;
    static bool hasKey = false;
    static bool hasTorch = false;
    static bool treasureFound = false;
    static string[] inventory = new string[3];
    static int itemCount = 0;
    static bool isPlaying = true;

    static void Main(string[] args)
    {
        bool playAgain = true;

        while (playAgain)
        {
            ResetGame();
            StartGame();
            Scene_Beach(); // entry point

            Console.WriteLine("\nPlay again? (yes/no)");
            string resp = Console.ReadLine().Trim().ToLower();
            playAgain = (resp == "y" || resp == "yes");
        }

        Console.WriteLine("Thanks for playing The Lost Treasure!");
    }

    // --- Helpers / Utilities ---

    static void ResetGame()
    {
        playerHealth = 100;
        hasKey = false;
        hasTorch = false;
        treasureFound = false;
        itemCount = 0;
        isPlaying = true;
        for (int i = 0; i < inventory.Length; i++) inventory[i] = null;
    }

    static void DisplayStatus()
    {
        Console.WriteLine($"\n--- {playerName}'s Status ---");
        Console.WriteLine($"Health: {playerHealth}");
        Console.Write("Inventory: ");
        if (itemCount == 0) Console.WriteLine("(empty)");
        else
        {
            for (int i = 0; i < itemCount; i++)
                Console.Write(inventory[i] + (i < itemCount - 1 ? ", " : ""));
            Console.WriteLine();
        }
        Console.WriteLine("--------------------------");
    }

    static void AddToInventory(string item)
    {
        if (itemCount < inventory.Length)
        {
            inventory[itemCount] = item;
            itemCount++;
            Console.WriteLine($"\nYou picked up: {item}");
        }
        else
        {
            Console.WriteLine("\nYour inventory is full! Can't pick this up.");
        }
    }

    static int GetChoice(int min, int max)
    {
        while (true)
        {
            Console.Write("\nEnter choice: ");
            string s = Console.ReadLine().Trim();
            if (int.TryParse(s, out int val) && val >= min && val <= max)
                return val;
            Console.WriteLine($"Please enter a number between {min} and {max}.");
        }
    }

    static void Pause()
    {
        Console.WriteLine("\n(Press Enter to continue)");
        Console.ReadLine();
    }

    static bool CheckAlive()
    {
        if (playerHealth <= 0)
        {
            EndGame("lose", "Your health fell to zero.");
            return false;
        }
        return true;
    }

    static void EndGame(string outcome, string message = "")
    {
        isPlaying = false;
        Console.Clear();
        DisplayStatus();
        if (!string.IsNullOrEmpty(message)) Console.WriteLine("\n" + message);
        if (outcome == "win")
            Console.WriteLine("\n You found the Lost Treasure! You win!");
        else
            Console.WriteLine("\n You died. Game over.");
        Console.WriteLine("\nThe End.");
    }

    // --- NEW: Logging helper ---
    static void LogStatusToFile()
    {
        try
        {
            string fileName = (string.IsNullOrWhiteSpace(playerName) ? "Player" : playerName) + ".txt";
            // prepare inventory items up to 3
            string i1 = inventory.Length > 0 && inventory[0] != null ? inventory[0] : "";
            string i2 = inventory.Length > 1 && inventory[1] != null ? inventory[1] : "";
            string i3 = inventory.Length > 2 && inventory[2] != null ? inventory[2] : "";

            string line = $"{playerHealth},{hasKey},{hasTorch},{treasureFound},{itemCount},{i1},{i2},{i3}";
            File.AppendAllText(fileName, line + Environment.NewLine);
            Console.WriteLine($"\nStatus logged to '{fileName}'.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\nFailed to log status: {ex.Message}");
        }
    }

    // --- Required Functions / Scenes ---

    // StartGame(): welcome and get player name
    static void StartGame()
    {
        Console.Clear();
        Console.WriteLine("Welcome to: THE LOST TREASURE");
        Console.Write("Enter your name, brave explorer: ");
        playerName = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(playerName)) playerName = "Explorer";

        Console.WriteLine($"\nHello {playerName}!");
        Console.WriteLine("Rules: enter numbers to choose. You start with 100 health. Inventory holds 3 items.");
        Pause();
    }

    // Scene 1: Beach (choice -> Jungle or Search Beach)
    static void Scene_Beach()
    {
        if (!isPlaying) return;
        while (true)
        {
            Console.Clear();
            Console.WriteLine("\n--- Scene: The Beach ---");
            Console.WriteLine("You wake on a sandy shore under a blazing sun. Inland you see dense jungle; along the shore are rocky coves.");
            DisplayStatus();

            Console.WriteLine("\n1) Go into the Jungle.");
            Console.WriteLine("2) Search the Beach and the Coves.");
            Console.WriteLine("3) Log Status");
            int c = GetChoice(1, 3);

            if (c == 3)
            {
                LogStatusToFile();
                Pause();
                continue;
            }

            if (!isPlaying) return;
            if (c == 1) { Scene_Jungle(); return; }
            else { Scene_BeachSearch(); return; }
        }
    }

    // Scene 2a: Beach Search (find torch or rope; leads to Cave or Cliff)
    static void Scene_BeachSearch()
    {
        if (!isPlaying) return;
        while (true)
        {
            Console.Clear();
            Console.WriteLine("\n--- Scene: Beach Search ---");
            Console.WriteLine("You comb the beach. In a pool of tidewater you see something glinting.");
            DisplayStatus();

            Console.WriteLine("\n1) Reach into the tidepool to grab the object.");
            Console.WriteLine("2) Ignore it and walk to the higher rocks (the cliff).");
            Console.WriteLine("3) Log Status");
            int c = GetChoice(1, 3);

            if (c == 3)
            {
                LogStatusToFile();
                Pause();
                continue;
            }

            if (c == 1)
            {
                Console.WriteLine("\nYou pull out an old torch wrapped in oilskin — it still seems usable!");
                AddToInventory("Torch");
                hasTorch = true;
                Pause();
                Console.WriteLine("\nYou now see a dark cave mouth nearby.");
                Pause();
                Scene_CaveEntrance();
                return;
            }
            else
            {
                Console.WriteLine("\nYou move toward the rocks and the cliff. The wind is strong.");
                Pause();
                Scene_Cliff();
                return;
            }
        }
    }

    // Scene 2b: Jungle (decision to open chest or not — chest may be trapped)
    static void Scene_Jungle()
    {
        if (!isPlaying) return;
        while (true)
        {
            Console.Clear();
            Console.WriteLine("\n--- Scene: Jungle ---");
            Console.WriteLine("The jungle is humid and full of calls. You find an old wooden chest, half-buried in vines.");
            DisplayStatus();

            Console.WriteLine("\n1) Try to open the chest right away.");
            Console.WriteLine("2) Leave it alone and search further into the jungle.");
            Console.WriteLine("3) Log Status");
            int c = GetChoice(1, 3);

            if (c == 3)
            {
                LogStatusToFile();
                Pause();
                continue;
            }

            if (c == 1)
            {
                Console.WriteLine("\nYou pry the lid open — it's booby-trapped!");
                Console.WriteLine("A dart shoots out, hitting your arm. You take 40 damage.");
                playerHealth -= 40;
                if (!CheckAlive()) return;
                Pause();

                Console.WriteLine("\nUnder the lining you still find a small iron key.");
                AddToInventory("Key");
                hasKey = true;
                Pause();

                // opening the chest leads to village path
                Scene_Village();
                return;
            }
            else
            {
                Console.WriteLine("\nYou avoid the chest and push deeper. After a while you find a narrow path leading to an abandoned village.");
                Pause();
                Scene_Village();
                return;
            }
        }
    }

    // Scene 3: Village (search or rest -> consequences)
    static void Scene_Village()
    {
        if (!isPlaying) return;
        while (true)
        {
            Console.Clear();
            Console.WriteLine("\n--- Scene: Abandoned Village ---");
            Console.WriteLine("Cracked windows, empty wells — the village is eerie.");
            DisplayStatus();

            Console.WriteLine("\n1) Search the houses for supplies.");
            Console.WriteLine("2) Rest on the benches to recover.");
            Console.WriteLine("3) Log Status");
            int c = GetChoice(1, 3);

            if (c == 3)
            {
                LogStatusToFile();
                Pause();
                continue;
            }

            if (c == 1)
            {
                Console.WriteLine("\nYou search quietly but a wild dog leaps from a roof and bites you!");
                playerHealth -= 30;
                if (!CheckAlive()) return;
                Pause();

                Console.WriteLine("\nIn a cupboard you find a coil of rope. It might help climbing.");
                AddToInventory("Rope");
                Pause();

                Console.WriteLine("\nYou notice two routes from the village: a path descending to a dark cave and a rugged trail up to a temple on a cliff.");
                Pause();
                Scene_DecideCaveOrTemple();
                return;
            }
            else
            {
                Console.WriteLine("\nYou rest for a while and recover 20 health (but time passes).");
                playerHealth += 20;
                if (playerHealth > 100) playerHealth = 100;
                Pause();

                Console.WriteLine("\nAfter resting you see both the cave path and the temple trail available.");
                Pause();
                Scene_DecideCaveOrTemple();
                return;
            }
        }
    }

    // Decision scene: go to Cave entrance or climb to Temple/Cliff
    static void Scene_DecideCaveOrTemple()
    {
        if (!isPlaying) return;
        while (true)
        {
            Console.Clear();
            Console.WriteLine("\n--- Scene: Crossroads ---");
            DisplayStatus();

            Console.WriteLine("\n1) Head to the Cave.");
            Console.WriteLine("2) Climb to the Temple on the Cliff.");
            Console.WriteLine("3) Log Status");
            int c = GetChoice(1, 3);

            if (c == 3)
            {
                LogStatusToFile();
                Pause();
                continue;
            }

            if (c == 1) { Scene_CaveEntrance(); return; }
            else { Scene_TemplePath(); return; }
        }
    }

    // Scene: Cliff (from beach direct) - risky, choice may lead to instant loss
    static void Scene_Cliff()
    {
        if (!isPlaying) return;
        while (true)
        {
            Console.Clear();
            Console.WriteLine("\n--- Scene: Cliff ---");
            Console.WriteLine("A narrow path runs along a sheer cliff. The waves crash below.");
            DisplayStatus();

            Console.WriteLine("\n1) Try to jump across a narrow gap to reach a hidden ledge.");
            Console.WriteLine("2) Carefully climb down using a rope (if you have one), or go back.");
            Console.WriteLine("3) Log Status");
            int c = GetChoice(1, 3);

            if (c == 3)
            {
                LogStatusToFile();
                Pause();
                continue;
            }

            if (c == 1)
            {
                Console.WriteLine("\nYou run and leap... but the gap is wider than it looks. You fall!");
                EndGame("lose", "The fall kills you instantly.");
                return;
            }
            else
            {
                if (Array.Exists(inventory, x => x == "Rope"))
                {
                    Console.WriteLine("\nUsing the rope you carefully descend to the hidden ledge and find a sealed map tucked in a bottle.");
                    AddToInventory("Map");
                    Pause();
                    Scene_TemplePath();
                    return;
                }
                else
                {
                    Console.WriteLine("\nYou have no rope. It's too dangerous to proceed—returning to the Village.");
                    Pause();
                    Scene_Village();
                    return;
                }
            }
        }
    }

    // Scene: Cave Entrance (need torch to enter safely)
    static void Scene_CaveEntrance()
    {
        if (!isPlaying) return;
        while (true)
        {
            Console.Clear();
            Console.WriteLine("\n--- Scene: Cave Entrance ---");
            Console.WriteLine("A yawning cave mouth exhales cold air.");
            DisplayStatus();

            if (!hasTorch)
            {
                Console.WriteLine("\nIt's pitch black inside. Without a torch you'll be stumbling in the dark.");
                Console.WriteLine("\n1) Enter anyway (risky).");
                Console.WriteLine("2) Go back and search for a torch / other path.");
                Console.WriteLine("3) Log Status");
                int c = GetChoice(1, 3);

                if (c == 3)
                {
                    LogStatusToFile();
                    Pause();
                    continue;
                }

                if (c == 1)
                {
                    Console.WriteLine("\nYou stumble and trigger a tripwire — darts spray from the walls. You take 60 damage.");
                    playerHealth -= 60;
                    if (!CheckAlive()) return;
                    Pause();
                    Console.WriteLine("\nBleeding and weak, you find an old iron key half-buried.");
                    AddToInventory("Key");
                    hasKey = true;
                    Pause();
                    Scene_DeepCave();
                    return;
                }
                else
                {
                    Console.WriteLine("\nYou step away to search for a torch or another route.");
                    Pause();
                    Scene_BeachSearch(); // go to beach search where torch can be found
                    return;
                }
            }
            else
            {
                Console.WriteLine("\nWith your torch lit, you enter the cave safely.");
                Console.WriteLine("\n1) Proceed deeper into the cave.");
                Console.WriteLine("2) Go back.");
                Console.WriteLine("3) Log Status");
                int c = GetChoice(1, 3);

                if (c == 3)
                {
                    LogStatusToFile();
                    Pause();
                    continue;
                }

                if (c == 1) { Pause(); Scene_DeepCave(); return; }
                else { Pause(); Scene_Beach(); return; }
            }
        }
    }

    // Scene: Deep Cave (requires key to open treasure)
    static void Scene_DeepCave()
    {
        if (!isPlaying) return;
        while (true)
        {
            Console.Clear();
            Console.WriteLine("\n--- Scene: Deep Cave ---");
            Console.WriteLine("Deep inside the cave you find a massive stone door and behind it, the legendary treasure chest.");
            DisplayStatus();

            Console.WriteLine("\n1) Inspect the stone door (might contain a puzzle).");
            Console.WriteLine("2) Try to open the treasure chest now (if you have a key).");
            Console.WriteLine("3) Log Status");
            int c = GetChoice(1, 3);

            if (c == 3)
            {
                LogStatusToFile();
                Pause();
                continue;
            }

            if (c == 1)
            {
                Console.WriteLine("\nThe door holds a riddle: 'I light the dark but am not the sun.'");
                Console.WriteLine("1) Answer: Torch");
                Console.WriteLine("2) Answer: Moon");
                int a = GetChoice(1, 2);
                if (a == 1 && hasTorch)
                {
                    Console.WriteLine("\nCorrect — the door opens. You are led to the chest.");
                    Pause();
                    // now proceed to chest
                    if (hasKey)
                    {
                        Console.WriteLine("\nYou use the key to open the chest — inside, the Lost Treasure glows!");
                        EndGame("win");
                        return;
                    }
                    else
                    {
                        Console.WriteLine("\nBut the chest is locked — you need a key.");
                        Pause();
                        Scene_Village(); // allow player to return to village to find key
                        return;
                    }
                }
                else
                {
                    Console.WriteLine("\nWrong answer or missing item — a trap triggers! Poisonous gas fills the room.");
                    playerHealth -= 50;
                    if (!CheckAlive()) return;
                    Pause();
                    Scene_Village();
                    return;
                }
            }
            else
            {
                if (hasKey)
                {
                    Console.WriteLine("\nYou use your key to open the treasure chest... the legendary Lost Treasure is yours!");
                    EndGame("win");
                    return;
                }
                else
                {
                    Console.WriteLine("\nThe chest is locked and heavy. You need a key.");
                    Pause();
                    Scene_Village();
                    return;
                }
            }
        }
    }

    // Scene: Temple Path / Cliff Temple (alternate win opportunity or trap)
    static void Scene_TemplePath()
    {
        if (!isPlaying) return;
        while (true)
        {
            Console.Clear();
            Console.WriteLine("\n--- Scene: Temple Path ---");
            Console.WriteLine("You climb a narrow trail to an ancient temple on the cliff.");
            DisplayStatus();

            Console.WriteLine("\n1) Enter the temple's inner sanctum.");
            Console.WriteLine("2) Explore the outer courtyard (search for items).");
            Console.WriteLine("3) Log Status");
            int c = GetChoice(1, 3);

            if (c == 3)
            {
                LogStatusToFile();
                Pause();
                continue;
            }

            if (c == 2)
            {
                Console.WriteLine("\nYou find an old brazier and a rusted key hidden in a statue.");
                if (!hasKey)
                {
                    AddToInventory("Key");
                    hasKey = true;
                }
                else Console.WriteLine("But you already have a key.");
                Pause();
                Scene_TempleInner();
                return;
            }
            else
            {
                Scene_TempleInner();
                return;
            }
        }
    }

    // Scene: Temple Inner Sanctum (risky puzzle — can lead to win if you have torch+key)
    static void Scene_TempleInner()
    {
        if (!isPlaying) return;
        while (true)
        {
            Console.Clear();
            Console.WriteLine("\n--- Scene: Temple Inner Sanctum ---");
            Console.WriteLine("The inner chamber is dim, with a pedestal holding a golden chest.");
            DisplayStatus();

            Console.WriteLine("\n1) Light the brazier (requires torch) to read the inscription.");
            Console.WriteLine("2) Force the chest open now.");
            Console.WriteLine("3) Log Status");
            int c = GetChoice(1, 3);

            if (c == 3)
            {
                LogStatusToFile();
                Pause();
                continue;
            }

            if (c == 1)
            {
                if (hasTorch)
                {
                    Console.WriteLine("\nThe inscription reveals a mechanism — with a key inserted, the chest will open safely.");
                    if (hasKey)
                    {
                        Console.WriteLine("\nYou insert the key. The chest springs open — treasure! ");
                        EndGame("win");
                        return;
                    }
                    else
                    {
                        Console.WriteLine("\nYou lack the key. Perhaps someone in the village had one.");
                        Pause();
                        Scene_Village();
                        return;
                    }
                }
                else
                {
                    Console.WriteLine("\nWithout a torch, you stumble and topple a brazier — flames scorch you for 40 damage.");
                    playerHealth -= 40;
                    if (!CheckAlive()) return;
                    Pause();
                    Scene_Village();
                    return;
                }
            }
            else
            {
                Console.WriteLine("\nYou try to force the chest — it's trapped! The floor gives way and you fall into a pit.");
                EndGame("lose", "The pit was deep and you could not escape.");
                return;
            }
        }
    }
}
