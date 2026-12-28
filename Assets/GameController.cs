using UnityEngine;

public class GameController : MonoBehaviour
{
    Vector2 checkpointPos;
    void Start()
    {
        checkpointPos = transform.position;
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Obstacle"))
        {
            Die();
        }
    }

    public void UpdateCheckpoint(Vector2 pos)
    {
        checkpointPos = pos;
    }
    void Die()
    {
        transform.position = checkpointPos;
    }  
    void Respawn()
    {
        transform.position = checkpointPos;
    }
}
