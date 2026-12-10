using UnityEngine;

public class Peggle : MonoBehaviour
{
    public int scoreValue = 10; // The score value for this peg
    public int hitPoints = 3; // The number of hits required to destroy the peg

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ball"))
        {
            hitPoints--;
            Debug.Log("Peg hit! Remaining hit points: " + hitPoints);

            if (hitPoints <= 0)
            {
                // Add score to the ScoreManager
                ScoreManager.Instance.AddScore(scoreValue);
                Destroy(gameObject);
            }
        }
    }
}
