using UnityEngine;

public class Warrior : Player
{
    
    public Warrior(int health, int power, string name)
    {
        Health = health;
        Power = power;
        Name = name;
    }

    public override void Attack()
    {
        Debug.Log("Warrior is attacking with an axe");
    }

} // class
