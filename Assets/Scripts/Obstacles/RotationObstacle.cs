using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG;
public class RotationObstacle : MonoBehaviour
{
    [SerializeField] float turnSpeed;
    [SerializeField] bool turnLeft;
    [SerializeField] bool turnRight;

    private Transform transform;

    private void Start()
    {
        transform = gameObject.GetComponent<Transform>();

        if (turnLeft)
            turnRight = false;
        else
            turnRight = true;

    }

    private void FixedUpdate()
    {
        if (turnLeft)
            transform.Rotate(Vector3.forward, turnSpeed * Time.deltaTime);

        if (turnRight)
            transform.Rotate(Vector3.back, turnSpeed * Time.deltaTime);

    }
}
