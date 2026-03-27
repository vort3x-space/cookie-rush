using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CookieSpawner : MonoBehaviour
{
    public GameObject cookie;
    public int cookieCount;
    public float spawnRange;
    public Transform spawnPoint;
    [Range(-1f, 1f)]
    public float spawnPosition = 0f;
    public GameController gameController;
    public DrawHandler drawHandler;

    void Start()
    {
        spawnPoint.position = new Vector3(spawnPosition, spawnPoint.position.y, spawnPoint.position.z);
        //StartSpawnCookies();
    }
    public void StartSpawnCookies()
    {
        StartCoroutine(SpawnCookies());
    }
    private IEnumerator SpawnCookies()
    {
        drawHandler.enabled = false;

        yield return new WaitForEndOfFrame();

        int spawnedCount = 0;

        for (int i = 0; i < cookieCount; i++)
        {
            Vector3 spawnPos = spawnPoint.position;
            spawnPos.x += Random.Range(-0.2f, 0.2f);

            GameObject ck = Instantiate(cookie, spawnPos, Quaternion.identity);
            spawnedCount++;

            if (i == cookieCount - 1)
            {
                ck.name = "LastCookie";
                gameController.SetLastCookie(ck, true);
            }

            yield return new WaitForSeconds(spawnRange);
        }

    }

}
