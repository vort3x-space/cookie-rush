using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MovingObstacleHandler : MonoBehaviour
{
    public enum MovementDirection
    {
        RightLeft,
        UpDown
    }

    public MovementDirection direction;
    public float moveSpeed = 5f;
    public float moveDistance = 3f;
    private Vector3 startPosition;
    private Vector3 targetPosition;
    private bool movingRightOrUp = true;

    public bool isLocalVector;
    void Start()
    {
        startPosition = transform.position;
        UpdateTargetPosition();
    }

    void Update()
    {
        transform.position = Vector3.MoveTowards(transform.position, targetPosition, moveSpeed * Time.deltaTime);

        if (Vector3.Distance(transform.position, targetPosition) < 0.01f)
        {
            UpdateTargetPosition();
        }
    }

    void UpdateTargetPosition()
    {
        if (isLocalVector)
        {
            switch (direction)
            {
                case MovementDirection.RightLeft:
                    float distanceToMove = movingRightOrUp ? moveDistance : -moveDistance;
                    targetPosition = startPosition + transform.right * distanceToMove;
                    movingRightOrUp = !movingRightOrUp;
                    break;
                case MovementDirection.UpDown:
                    float distanceToMoveVertical = movingRightOrUp ? moveDistance : -moveDistance;
                    targetPosition = startPosition + transform.up * distanceToMoveVertical;
                    movingRightOrUp = !movingRightOrUp;
                    break;
            }
        }
        else
        {
            switch (direction)
            {
                case MovementDirection.RightLeft:
                    float distanceToMove = movingRightOrUp ? moveDistance : -moveDistance;
                    targetPosition = startPosition + Vector3.right * distanceToMove;
                    movingRightOrUp = !movingRightOrUp;
                    break;
                case MovementDirection.UpDown:
                    float distanceToMoveVertical = movingRightOrUp ? moveDistance : -moveDistance;
                    targetPosition = startPosition + Vector3.up * distanceToMoveVertical;
                    movingRightOrUp = !movingRightOrUp;
                    break;
            }
        }

    }
}
