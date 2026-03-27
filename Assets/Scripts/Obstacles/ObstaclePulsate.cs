using System.Collections;
using UnityEngine;

public class ObstaclePulsate : MonoBehaviour
{
    public float pulseScale = 0.9f;
    public float pulseDuration = 0.1f;

    private Vector3 originalScale;
    private bool isPulsing = false;

    private void Awake()
    {
        originalScale = transform.localScale;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("cookie") && !isPulsing)
        {
            StartCoroutine(Pulse());
        }
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("cookie") && !isPulsing)
        {
            StartCoroutine(Pulse());
        }
    }

    private IEnumerator Pulse()
    {
        isPulsing = true;

        transform.localScale = originalScale * pulseScale;
        yield return new WaitForSeconds(pulseDuration);

        transform.localScale = originalScale;
        isPulsing = false;
    }
}
