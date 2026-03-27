using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WindHandler : MonoBehaviour
{

    public Direction windDirection = Direction.Right;

    public enum Direction
    {
        Right,
        Left,
        Up,
        Down,
    }

    public float windForce = 100f;
    private void OnTriggerStay2D(Collider2D collision)
    {
        Rigidbody2D rb = collision.GetComponent<Rigidbody2D>();

        if (rb != null)
        {
            //if(rb.gravityScale > 0.1)
            //{
            //    rb.gravityScale = 0.1f;
            //    rb.AddForce(Vector2.up * windForce/50 * Time.fixedDeltaTime, ForceMode2D.Impulse);
            //}
            //else
            //{
            //    rb.gravityScale = .5f;
            //}
            Vector2 forceDirection = GetWindDirectionVector();
            rb.AddForce(forceDirection * windForce * Time.fixedDeltaTime, ForceMode2D.Force);
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        //Rigidbody2D rb = collision.GetComponent<Rigidbody2D>();
        //if (rb != null)
        //{
        //    // RigidBody bile�eni olan cisimlere sadece kuvvet uygula
        //    if (rb.gravityScale < 1)
        //    {
        //        rb.gravityScale = 1f;
        //    }
        //}
    }

    private Vector2 GetWindDirectionVector()
    {
        switch (windDirection)
        {
            case Direction.Up:
                return transform.up;
            case Direction.Down:
                return -transform.up;
            case Direction.Left:
                return -transform.right;
            case Direction.Right:
                return transform.right;
            default:
                return transform.right;
        }
    }
}
