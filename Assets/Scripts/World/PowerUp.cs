using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PowerUp : MonoBehaviour
{
    Rigidbody2D rb;
    public float moveSpeed;

    // Start is called before the first frame update
    void Start()
    {
        rb = gameObject.GetComponent<Rigidbody2D>();
        if (gameObject.transform.position.x >
        GameObject.FindGameObjectWithTag("Player").transform.position.x)
        {
            moveSpeed = 2;
        }
        else
        {
            moveSpeed = -2;
        }
    }

    private void FixedUpdate()
    {
        movement();
    }

    void movement()
    {
        rb.velocity = new Vector2(moveSpeed, rb.velocity.y);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Wall"))
        {
            moveSpeed *= -1;
        }

        if (collision.gameObject.CompareTag("Player")){
            Player p = collision.gameObject.GetComponent<Player>();
            p.scaleChange(1.5f);
            p.entity.hp++;
            Destroy(this.gameObject);
        }
    }
}
