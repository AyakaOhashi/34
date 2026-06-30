using System;
using System.IO;
using System.Text.Json;

class Program
{
    static void Main(string[] args)
    {
        GameCharacter hero = new GameCharacter
        {
            Name = "Agus",
            ClassType = "Mage",
            Level = 10,
            Health = 80,
            Mana = 120
        };

        // Serialize
        string json = JsonSerializer.Serialize(hero);

        // Save to file
        File.WriteAllText("character.json", json);

        Console.WriteLine("Character Saved to character.json");

        // Read from file
        string loadedJson = File.ReadAllText("character.json");

        // Deserialize
        GameCharacter loadedHero =
            JsonSerializer.Deserialize<GameCharacter>(loadedJson);

        Console.WriteLine("\nLoading character...\n");

        Console.WriteLine($"Name: {loadedHero.Name}");
        Console.WriteLine($"Class: {loadedHero.ClassType}");
        Console.WriteLine($"Level: {loadedHero.Level}");
        Console.WriteLine($"Health: {loadedHero.Health}");
        Console.WriteLine($"Mana: {loadedHero.Mana}");
    }
}