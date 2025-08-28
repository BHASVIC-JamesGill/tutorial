using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
public class LearningHowToProgram : MonoBehaviour
{
    /*

    float speed = 1.4f;
    double mana = 1.5;
    int health = 100;
    string name = "Fred";
    bool isDead = false;
    char letter = 'a';

    */

    // comment

    /*
     anything inside here is a comment
     */

    /*
    private void Start()
    {
        //CalculateTwoNumbers();
        //CalculateTwoNumbers(30, 22);
        //Debug.Log("The sum is " + ReturnTwoNumbers());
        Debug.Log("The sum is: " + ReturnTwoNumbers(2, 3));

    }

    void CalculateTwoNumbers()
    {
        Debug.Log("Print from function");

        float a = 10;
        float b = 20;
        float c = a + b;

        Debug.Log("The sum of a and b is: " + c);
    }
    void CalculateTwoNumbers(float a, float b)
    {
        Debug.Log("The sum of a and b is: " + (a + b));
    }

    float ReturnTwoNumbers()
    {
        return 20 + 30;
    }

    float ReturnTwoNumbers(float a, float b)
    {
        return a + b;
    }

    */

    /*
    private void Start()
    {
        float health = 47;

        /*

        if (health <= 0){
            // if health <= 0 condition is true, this code is executed

            
            if ()
            {

            }
            
        } 
        else if (health < 50)
        {

        }
        else
        {

        }

        if(health < 20 || health < 30)
        {

        }
        */

    /*
    switch (health)
    {
        case 100:
            Debug.Log("Health is 100");
            break;
        case 50:
            Debug.Log("Health is 50");
            break;
        case 0:
            Debug.Log("Health is 0");
            break;
        default:
            Debug.Log("Health is not 0, 50 or 100");
            break;
    }
    

    private void Start()
    {
        //int iterationTime = 10;

        //for (int i = 0; i < iterationTime; i++)
        //{
        //    Debug.Log("The value is " + i);
        //}

        //int i = 0;

        //while (i < 10)
        //{
        //    Debug.Log("i = " + i);
        //    i++;
        //}
    }

    */

    /*
    private void Start()
    {
        StartCoroutine(ExecuteSomething());
        StartCoroutine("ExecuteSomething");
        StopCoroutine("ExecuteSomething");
    }

    IEnumerator ExecuteSomething()
    {
        yield return new WaitForSeconds(2f);
        Debug.Log("Something is executed");
    }

    */

    /*
    Player warrior;
    Player archer;

    private void Start()
    {
        warrior = new Player(100, 20, "Warrior");
        //archer = new Player(80, 10, "Archer");

        //warrior.Info();
        //archer.Info();

        //warrior.Attack();

        warrior.Health = 50;

        Debug.Log("the health of the warrior is " + warrior.Health);
    }

    */

    /*
    private void Start()
    {
        Warrior warrior = new Warrior(3, 5, "Warrior");
        warrior.Info();
        warrior.Attack();
    }
    */


    private Transform myTransform;
    private Rigidbody2D myBody;
    private BoxCollider2D myCollider;
    private AudioSource audioSource;
    private Animator anim;
    private void Start()
    {
        myBody = GetComponent<Rigidbody2D>();
        audioSource = GetComponent<AudioSource>();
        audioSource.Play();
        myTransform = transform;
        myTransform.position = new Vector3(10, 20, 30);
    }
}
