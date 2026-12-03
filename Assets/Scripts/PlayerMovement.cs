using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float Speed;
    Rigidbody2D rb;
    public Vector2 moveDir;
    void Start()
    {

        rb = GetComponent<Rigidbody2D>();

    }

    // Update is called once per frame
    void Update()
    {
        inputManagement();
    }

    private void FixedUpdate()
    {
        Move();
    }
    void inputManagement ()
    {
        float moveX = Input.GetAxisRaw("Horizontal");
        float moveY = Input.GetAxisRaw("Vertical");

        moveDir = new Vector2(moveX, moveY).normalized;

    }

    void Move() 
    {
        rb.velocity = new Vector2(moveDir.x * Speed, moveDir.y * Speed);
    }
}
