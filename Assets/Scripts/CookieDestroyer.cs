using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CookieDestroyer : MonoBehaviour
{
    public GameController gameController;

    [Header("Kurabiye Ayarları")]
    public GameObject cookiePrefab;
    public float holdTime = 5f;
    public int multiplier = 2;
    public float ejectForce = 3f;

    [Header("Dönüş Ayarları")]
    public float targetRotationZ = -60f;
    public float rotationDuration = 1.5f;

    private HashSet<GameObject> processedCookies = new();
    private bool isRotating = false;
    public Transform cookieEjectPoint;
    private List<GameObject> cookiesInGlass = new();

    private void Start()
    {
        if (gameController == null)
            gameController = FindObjectOfType<GameController>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.layer == LayerMask.NameToLayer("SpawnedCookie"))
            return;

        if (processedCookies.Contains(collision.gameObject))
            return;

        if (collision.CompareTag("cookie") && cookiePrefab != null)
        {
            Vector3 localOffset = new Vector3(
                Random.Range(-1.8f, 1.8f),
                Random.Range(-0.6f, 1.2f),
                0f
            );

            collision.transform.SetParent(transform);
            collision.transform.localPosition = localOffset;

            Rigidbody2D rb = collision.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                rb.velocity = Vector2.zero;
                rb.simulated = false;
            }

            Collider2D col = collision.GetComponent<Collider2D>();
            if (col != null)
                col.enabled = false;

            cookiesInGlass.Add(collision.gameObject);


            StartCoroutine(HoldAndDuplicate(collision.gameObject));

        }
    }

    private IEnumerator HoldAndDuplicate(GameObject originalCookie)
    {
        if (gameController == null)
            gameController = FindObjectOfType<GameController>();

        yield return new WaitForSeconds(holdTime);

        if (!isRotating)
            StartCoroutine(SmoothRotateZ(targetRotationZ, rotationDuration));

        Vector3 ejectPos = cookieEjectPoint != null ? cookieEjectPoint.position : transform.position;
        GameObject lastSpawned = null;

        for (int i = 0; i < multiplier; i++)
        {
            Vector3 offset = new Vector3(Random.Range(-0.1f, 0.1f), 0, 0);
            GameObject newCookie = Instantiate(cookiePrefab, ejectPos + offset, Quaternion.identity);

            newCookie.layer = LayerMask.NameToLayer("SpawnedCookie");
            newCookie.tag = "cookie";

            if (newCookie.TryGetComponent<Rigidbody2D>(out var rb))
            {
                Vector2 forceDir = new Vector2(Random.Range(-0.3f, 0.3f), -1f).normalized;
                float force = Random.Range(0.4f, 0.8f);
                rb.AddForce(forceDir * force, ForceMode2D.Impulse);
            }

            lastSpawned = newCookie;
        }

        if (originalCookie.name == "LastCookie" && lastSpawned != null)
        {
            lastSpawned.name = "LastCookie";
            gameController.SetLastCookie(lastSpawned, true);
        }

        Destroy(originalCookie);
    }

    private IEnumerator SmoothRotateZ(float targetZ, float duration)
    {
        isRotating = true;

        float elapsed = 0f;
        float startZ = transform.rotation.eulerAngles.z;
        if (startZ > 180f) startZ -= 360f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            float z = Mathf.Lerp(startZ, targetZ, t);
            transform.rotation = Quaternion.Euler(0, 0, z);
            yield return null;
        }

        transform.rotation = Quaternion.Euler(0, 0, targetZ);
        isRotating = false;
    }
}
