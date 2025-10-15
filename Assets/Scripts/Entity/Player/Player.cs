using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using static UnityEngine.EventSystems.EventTrigger;

public class Player : MonoBehaviour
{
    public Entity entity;

    Rigidbody2D rb;

    public float move_speed;
    public float jump_force = 1.5f;
    public float jump_cut;

    public bool isSliding;

    float count;

    public bool isInvincible;

    public float RayLength;
    public LayerMask GroundLayer;
    public bool IsGrounded => Physics2D.Raycast(transform.position, Vector2.down, RayLength);

    // Start is called before the first frame update
    void Start()
    {
        rb = gameObject.GetComponent<Rigidbody2D>();
        entity = gameObject.GetComponent<Entity>();
        entity.base_speed = 2.5f;
        move_speed = entity.base_speed;
        count = 0;
        isInvincible = false;
    }

    void FixedUpdate()
    {
        sdMove();
    }

    // Update is called once per frame
    private void Update()
    {
        jumpImput();
        cutJump();
        if (isInvincible)
        {
            invincible();
        }
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("IceGround"))
        {
            isSliding = true;
        }

        else
        {
            isSliding = false;
        }
    }

    void sdMove() 
    {
        float horizontal = Input.GetAxisRaw("Horizontal");


        if (IsGrounded)
        {
            rb.AddForce(new Vector2(horizontal * move_speed, 0));
        }
        else
        {
            rb.AddForce(new Vector2(horizontal * move_speed * 0.66f, 0));
        }
    }

    public void jump()
    {
        rb.AddForce(Vector2.up * jump_force, ForceMode2D.Impulse);
    }

    void jumpImput()
    {
        if (Input.GetKeyDown(KeyCode.Space) && IsGrounded)
        {
            Debug.Log("Jogador está no chão, executando a lógica de pular!");
            jump();
        }
    }

    void cutJump()
    {
        if (Input.GetKeyUp(KeyCode.Space) && rb.velocity.y > 0)
        {
            rb.velocity = new Vector2(rb.velocity.x, rb.velocity.y / jump_cut);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("EnemyHead"))
        {
            Destroy(collision.gameObject.transform.parent.gameObject);
            jump();
        }
    }

    public void scaleChange(float scale = 1)
    {
        rb.transform.localScale = new Vector3(1, scale, transform.localScale.z);
    }

    void invincible()
    {
        if (count <= 3)
        {
            count += Time.deltaTime;
        }
        else
        {
            isInvincible = false;
        }
        SetIntangible(isInvincible);
    }

    void SetIntangible(bool state)
    {
        Physics2D.IgnoreLayerCollision(LayerMask.NameToLayer("Player"), LayerMask.NameToLayer("Enemy"), state);
    }

    public void damage()
    {
        if (!isInvincible)
        {
            isInvincible = true;
            entity.hp--;
            isDead();
        }
    }

    public void isDead()
    {
        if (entity.hp == 0)
        {
            death();
        }
        else
        {
            scaleChange();
        }
    }
    public void death()
    {
        Destroy(gameObject);
    }
}
