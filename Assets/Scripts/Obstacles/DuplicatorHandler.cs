using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
public class DuplicatorHandler : MonoBehaviour
{
    public int multiplier;
    public float spawnRange;
    public int duplicateCount = 1;
    public GameObject cookie;
    public TextMeshProUGUI multiplierText;

    private void Start()
    {
        multiplierText.text = multiplier.ToString() + "X";
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("cookie") && duplicateCount > 0)
        {
            StartCoroutine(DuplicateCookie(collision.gameObject.transform));
            duplicateCount--;
        }
    }

    private IEnumerator DuplicateCookie(Transform spawnPos)
    {
        for (int i = 0; i < multiplier; i++)
        {
            Vector3 newSpawnPos = new Vector3(spawnPos.position.x + Random.Range(-0.1f, 0.1f), spawnPos.position.y, spawnPos.position.z);
            Instantiate(cookie, newSpawnPos, Quaternion.identity);
            yield return new WaitForSeconds(spawnRange);
        }

    }
}
