using System.Collections;
using UnityEngine;

public class Respawn : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private float speed = 5f;
    private Rigidbody2D rb;
    private bool isDropped = false;


    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.simulated = false;
        transform.position = new Vector2(0, 4);
    }


    private void Update()
    {
        if (target == null)
            return;

        if (isDropped == false)
        {
            Vector2 currentPosition = transform.position;
            Vector2 targetPosition = target.position;

            Vector2 newPosition = Vector2.MoveTowards(
                currentPosition,
                targetPosition,
                speed * Time.deltaTime
            );

            transform.position = new Vector3(
                newPosition.x,
                newPosition.y,
                transform.position.z
            );
        }

        if (Input.GetKeyDown(KeyCode.Space))
        {
            DropPlayer();
        }
        if (Input.GetKeyDown(KeyCode.R))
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
        Debug.Log("Respawn");
        transform.position = new Vector2(0, 4);
        rb.linearVelocity = new Vector2(0, 0);
        rb.simulated = false;
        isDropped = false;
    }


    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Respawn"))
        {
            Undo();
        }
    }
}
