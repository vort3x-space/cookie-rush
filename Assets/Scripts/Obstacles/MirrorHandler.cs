using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MirrorHandler : MonoBehaviour
{
    public Direction moveDirection = Direction.Right;

    public enum Direction
    {
        Right,
        Left,
        Up,
    }

    [SerializeField] float pushForce = 5f;

    void OnCollisionEnter2D(Collision2D collision)
    {
        Rigidbody2D rb = collision.gameObject.GetComponent<Rigidbody2D>();

        if (rb == null)
            return;

        Vector2 direction = Vector2.zero;

        switch (moveDirection)
        {
            case Direction.Right:
                direction = transform.right;
                break;
            case Direction.Left:
                direction = -transform.right;
                break;
            case Direction.Up:
                direction = transform.up;
                break;
        }

        rb.velocity = direction * pushForce;

    }
}
