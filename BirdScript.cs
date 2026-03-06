using UnityEngine;
using System.Collections;

public class BirdScript : MonoBehaviour
{
    public Rigidbody2D myRigidbody;
    public float flapStrength;

    public LogicScript logic;
    // Flag to prevent multiple game over calls
    private bool isDead = false;
    // Optional offset so the bird dies slightly before fully leaving the view
    public float bottomOffset = 0f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        logic = GameObject.FindGameObjectWithTag("Logic").GetComponent<LogicScript>();

    }

    // Update is called once per frame
    void Update()
    {   
        if(Input.GetKeyDown(KeyCode.Space)==true)
        {
            myRigidbody.linearVelocity = Vector2.up *flapStrength;
        }
    }

   

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (isDead) return;

        // Non-trigger collisions (e.g. pipe bodies) should end the game
        isDead = true;
        logic.gameOver();
    }


}
