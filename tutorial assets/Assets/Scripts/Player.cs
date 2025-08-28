
using UnityEngine;

public class Player
{

    private int _health;

    public int Health
    {
        get { return _health; }
        set { _health = value; }
    }

    private int _power;

    public int Power
    {
        get { return _power; }
        set { _power = value; }
    }
    private string _name;

    public string Name
    {
        get { return _name; }
        set { _name = value; }
    }

    public Player() { }
    public Player(int health, int power, string name)
    {
        Health = health;
        Power = power;
        Name = name;
    }

    //public int getHealth()
    //{
    //    return health;
    //}

    //public void setHealth(int health)
    //{
    //    this.health = health;
    //}

    public void Info()
    {
        Debug.Log("Health is: " + Health);
        Debug.Log("Power is: " + Power);
        Debug.Log("Name is: " + Name);
    }

    public virtual void Attack()
    {
        Debug.Log("Player is attacking with fire");
    }

} // class
