using System.Collections.Generic;
using UnityEngine;

public class BankCookie : MonoBehaviour
{
    public GameController gameController;
    public UILevelManager _UILevelManager;
    public GameObject particle;
    private HashSet<GameObject> collectedSet = new HashSet<GameObject>();
    private float lastSoundTime = 0f;
    private float soundCooldown = 0.5f;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!collision.CompareTag("cookie")) return;
        if (collectedSet.Contains(collision.gameObject)) return;
        collectedSet.Add(collision.gameObject);

        gameController.collectedCookies++;
        Transform t = collision.transform;
        GameObject p = Instantiate(particle, t);
        p.transform.parent = null;

        if (Time.time - lastSoundTime > soundCooldown)
        {
            AudioSource audio = p.GetComponentInChildren<AudioSource>();
            if (audio != null)
            {
                audio.Play();
                lastSoundTime = Time.time;
            }
        }

        int milestoneStep = gameController.piggyGrowthPercentStep;
        int cookiesPerStep = Mathf.FloorToInt((float)gameController.totalCookieCount * milestoneStep / 100f);

        if (cookiesPerStep > 0 && gameController.collectedCookies >= (gameController.scaleMilestoneIndex + 1) * cookiesPerStep)
        {
            gameController.scaleMilestoneIndex++;

            if (gameController.piggyBankTransform != null)
            {
                float scaleStep = 0.005f;
                float maxScale = gameController.piggyMaxScale;

                Vector3 currentScale = gameController.piggyBankTransform.localScale;
                float newUniformScale = currentScale.x + scaleStep;

                if (newUniformScale <= maxScale)
                {
                    Vector3 newScale = new Vector3(newUniformScale, newUniformScale, newUniformScale);
                    gameController.piggyBankTransform.localScale = newScale;
                    gameController.StartPiggyBreathLoop();
                }

            }
        }

        if (collision.name == "LastCookie")
        {
            gameController.LastCookieHit = true;
            Invoke(nameof(CallFinishGame), 3f);
        }

        Destroy(collision.gameObject, .1f);
        Destroy(p, .3f);
        _UILevelManager.SetCollectedText();
    }

    void CallFinishGame()
    {
        gameController.FinishGameCalculate();
    }
}