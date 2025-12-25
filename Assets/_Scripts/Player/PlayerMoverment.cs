using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMoverment : MonoBehaviour
{
    private Rigidbody2D rgbd2d;
    private Vector2 velocity = new Vector2(0f, 0f);
    private float speedUp = 0.5f;
    private float speedDown = 0.5f;
    [SerializeField] private float speedMax = 20f;
    private float speedHorizontal = 3f;
    public PlayerInput input;


    private void Awake()
    {
        this.rgbd2d = GetComponent<Rigidbody2D>();
    }

    private void FixedUpdate()
    {
        this.UpdateSpeed();
    }

    public void UpdateSpeed()
    {
        this.velocity.x = input.Horizontal * speedHorizontal;

        if (this.input.Vertical > 0)
        {
            this.velocity.y += speedUp;
            if (this.velocity.y > speedMax)
            {
                this.velocity.y = speedMax;
            }
        }
        else if (this.input.Vertical <= 0)
        {
            this.velocity.y -= speedDown;
            if (this.velocity.y < 0f) 
            { 
                this.velocity.y = 0f; 
            }
        }

        this.LimitHorizontal();
        this.rgbd2d.MovePosition(this.rgbd2d.position + this.velocity * Time.fixedDeltaTime);
    }

    public void LimitHorizontal()
    {
        if ((transform.position.x < -7 && input.Horizontal < 0) || (transform.position.x > 7 && input.Horizontal > 0))
        {
            this.velocity.x = 0f;
        }
    }

    public void StopMovement()
    {
        this.speedMax = 0f;
        this.speedHorizontal = 0f;
    }
}
