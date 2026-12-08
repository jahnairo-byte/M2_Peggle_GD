using UnityEngine;
using UnityEngine.XR;

public class Spawn : MonoBehaviour
{
    private Rigidbody2D rb;
    private bool isDropped = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.simulated = false;
        transform.position = new Vector2(0, 4);
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            DropPlayer();
        }

        if (Input.GetKeyDown(KeyCode.T))
        {
            Undo();
        }
    }

    private void DropPlayer()
    {
        if (isDropped == false)
        {
            rb.simulated = true;
            rb.linearVelocity = Vector2.zero; // Reset the velocity to zero
            isDropped = true;
        }
    }

    private void Undo()
    {
        Debug.Log("Respawn Triangle");
        transform.position = new Vector2(0, 4);
        rb.simulated = false;
        isDropped = false;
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
