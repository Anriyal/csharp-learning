using System;

public class Warm_up_12_14_2026
{
    public static void Main()
    {
        Player player = new Player("Abdullah");
        player.TakeDamage(40);
        player.TakeDamage(40);
        Console.WriteLine(player.IsAlive());
        player.TakeDamage(40);
        Console.WriteLine(player.IsAlive());

    }

}

class Player
{
    private string name;
    private int health;

    public Player(string name)
    {
        this.name = name;
        health = 100;
    }

    public void TakeDamage(int amount)
    {
        health = health - amount;
    }

    public bool IsAlive() => health > 0;

}