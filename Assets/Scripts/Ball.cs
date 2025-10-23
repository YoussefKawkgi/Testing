using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class Ball : MonoBehaviour
{
    [SerializeField] float ballSpeed = 20f;
    float maxInitialAngle = 0.67f;
    Rigidbody2D ballRb;
    Vector2 direction;

    private float startX = 1f;
    private float startY = 1f;

    // Start is called before the first frame update
    void Start()
    {
        ballRb = GetComponent<Rigidbody2D>();
        Invoke("GoBall", 1);
    }

    void GoBall()
    {
        Vector2 direction = Random.value < 0.5f ? Vector2.left : Vector2.right;

        direction.y = Random.Range(-maxInitialAngle, maxInitialAngle);
        ballRb.velocity = direction * ballSpeed;

    }

    void ResetBall()
    {
        Vector2 position = new Vector2(startX, startY);
        transform.position = position;
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Goal"))
        {
            ResetBall();
            GoBall();
        }    
    } 

}
