using UnityEngine;

public class CookieObstacleCollision : MonoBehaviour
{
    public GameObject particlePrefab;
    private float lastSoundTime;
    private float soundCooldown = 0.5f; // Minimum süre (saniye)

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("obstacle"))
        {
            PlayEffect();
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("obstacle"))
        {
            PlayEffect();
        }
    }

    private void PlayEffect()
    {
        GameObject p = Instantiate(particlePrefab, transform.position, Quaternion.identity);
        Vector3 scale = Vector3.one * 0.5f;
        p.transform.localScale = scale;

        foreach (Transform child in p.transform)
        {
            child.localScale = scale;
        }

        // Ses oynatma
        if (Time.time - lastSoundTime > soundCooldown)
        {
            AudioSource audio = p.GetComponentInChildren<AudioSource>();
            if (audio != null)
            {
                audio.Play();
                lastSoundTime = Time.time;
            }
        }

        Destroy(p, 0.2f);
    }
}