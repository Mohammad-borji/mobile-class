using System;
using System.Collections.Generic;

class Player
{
    public string Name;
    public int Health;
    public int Power;
    public int[] Position;
    public List<string> Inventory;

    public Player(string name, int health, int power, int x, int y)
    {
        Name = name;
        Health = health;
        Power = power;
        Position = new int[] { x, y };
        Inventory = new List<string>();
    }

    public void Move(string direction)
    {
        switch (direction)
        {
            case "w": if (Position[0] > 0) Position[0]--; break;
            case "s": if (Position[0] < 4) Position[0]++; break;
            case "a": if (Position[1] > 0) Position[1]--; break;
            case "d": if (Position[1] < 4) Position[1]++; break;
        }
    }

    public void Attack(Enemy enemy)
    {
        enemy.Health -= Power;
        Console.WriteLine($"\nYou attacked the enemy! Enemy health: {enemy.Health}");
        if (enemy.Health > 0)
        {
            Health -= enemy.Power;
            Console.WriteLine($"Enemy attacked you! Your health: {Health}");
        }
    }
}

class Enemy
{
    public int[] Position;
    public int Health;
    public int Power;

    public Enemy(int x, int y, int health, int power)
    {
        Position = new int[] { x, y };
        Health = health;
        Power = power;
    }
}

class Item
{
    public int[] Position;
    public string Name;

    public Item(int x, int y, string name)
    {
        Position = new int[] { x, y };
        Name = name;
    }
}

class Game
{
    static Player player = new Player("Hero", 100, 20, 2, 2);
    static Enemy enemy = new Enemy(3, 3, 50, 10);
    static Item item = new Item(1, 1, "Health Potion");

    static void DisplayWorld()
    {
        Console.Clear();
        for (int i = 0; i < 5; i++)
        {
            for (int j = 0; j < 5; j++)
            {
                if (player.Position[0] == i && player.Position[1] == j)
                    Console.Write(" P ");
                else if (enemy.Health > 0 && enemy.Position[0] == i && enemy.Position[1] == j)
                    Console.Write(" E ");
                else if (item.Position[0] == i && item.Position[1] == j)
                    Console.Write(" I ");
                else
                    Console.Write(" . ");
            }
            Console.WriteLine();
        }

        Console.WriteLine($"\nPlayer Health: {player.Health} | Power: {player.Power}");
        Console.WriteLine($"Inventory: [{string.Join(", ", player.Inventory)}]");

        if (enemy.Health > 0)
            Console.WriteLine($"\nEnemy at ({enemy.Position[0]}, {enemy.Position[1]}): Health: {enemy.Health}");
    }

    static void Main()
    {
        while (true)
        {
            DisplayWorld();
            Console.Write("\nMove (WASD) or Attack (F): ");
            string input = Console.ReadLine().ToLower();

            if (input == "f" && player.Position[0] == enemy.Position[0] && player.Position[1] == enemy.Position[1])
            {
                player.Attack(enemy);
                if (player.Health <= 0)
                {
                    Console.WriteLine("\nGame Over!");
                    break;
                }
                if (enemy.Health <= 0)
                {
                    Console.WriteLine("\nEnemy Defeated!");
                    enemy.Position = new int[] { -1, -1 };
                }
            }
            else
            {
                player.Move(input);
            }

            if (player.Position[0] == item.Position[0] && player.Position[1] == item.Position[1])
            {
                player.Inventory.Add(item.Name);
                item.Position = new int[] { -1, -1 };
                Console.WriteLine("\nYou picked up a Health Potion!");
            }
        }
    }
}




