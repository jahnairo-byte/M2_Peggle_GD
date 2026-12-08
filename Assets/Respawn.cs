using System.Collections;
using UnityEngine;

public class Respawn : MonoBehaviour
{
    // Reference to the Rigidbody2D component of the player
    private Rigidbody2D rb;

    // Initializes the Rigidbody2D component and sets the initial position of the player
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        transform.position = new Vector2(0, 4);
    }

    // Always checks for the "R" key press to reset the player's position and velocity
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            Undo();
        }
    }


    // Undoes the player's actions and resets their position
    private void Undo()
    {
        Debug.Log("Respawn");
        transform.position = new Vector2(0, 4);
        rb.linearVelocity = new Vector2(0, 0); 
    }

    // Detects collision with the respawn trigger and calls the Undo method
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Respawn"))
        {
            Undo();
        }
    }
}
