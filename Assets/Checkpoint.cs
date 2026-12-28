using UnityEngine;
 
public class Checkpoint : MonoBehaviour
{
    GameController gameController;
    public Transform RespawnPoint;
    private void Awake()
    {
        gameController = GameObject.FindGameObjectWithTag("Player").GetComponent<GameController>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            gameController.UpdateCheckpoint(RespawnPoint.position);
        }
    }

}