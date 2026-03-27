using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TeleportHandler : MonoBehaviour
{
    public Transform teleportDestination;
    public LaunchDirection launchDirection = LaunchDirection.Up;
    public float launchSpeed = 10f;

    [Header("Entry Portal Settings")]
    public bool isEntryPortal = false;
    public GameObject entryVFX;
    public float vfxDuration = 3f;

    private GameObject activeVFXInstance;

    void Start()
    {
        if (isEntryPortal && entryVFX != null)
        {
            activeVFXInstance = Instantiate(entryVFX, transform.position, Quaternion.identity, transform);
            StartCoroutine(DestroyVFXAfterDelay(vfxDuration));
        }
    }

    public enum LaunchDirection
    {
        Up,
        Down
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        Rigidbody2D ballRigidbody = other.GetComponent<Rigidbody2D>();
        if (ballRigidbody != null)
        {
            other.transform.position = teleportDestination.position;

            Vector2 direction = GetLaunchDirection(launchDirection);
            ballRigidbody.velocity = direction * launchSpeed;
        }
    }

    Vector2 GetLaunchDirection(LaunchDirection direction)
    {
        switch (direction)
        {
            case LaunchDirection.Up:
                return Vector2.up;
            case LaunchDirection.Down:
                return Vector2.down;
            default:
                return Vector2.up;
        }
    }

    IEnumerator DestroyVFXAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        if (activeVFXInstance != null)
        {
            Destroy(activeVFXInstance);
        }
    }
}
