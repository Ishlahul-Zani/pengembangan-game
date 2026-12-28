using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerCtrl : MonoBehaviour
{

    // 
    public float movSpeed;
    float speedX, speedY;
    Rigidbody2D rb;
    
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();  
    }

    // Bagian Movement
    void Update()
    {
        speedX = Input.GetAxisRaw("Horizontal") * movSpeed;
        speedY = Input.GetAxisRaw("Vertical") * movSpeed;
        rb.linearVelocity = new Vector2(speedX, speedY);

        // Flip Sprite
        if (speedX > 0)
        {
            transform.localScale = new Vector3(3, 3, 1);
        }
        else if (speedX < 0)
        {
            transform.localScale = new Vector3(-3, 3, 1);
        }
    }
    // Bagian Collision Biar Respawn
    public void colllisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Object"))
        {
            Debug.Log("Respawned");
        }
    }
}