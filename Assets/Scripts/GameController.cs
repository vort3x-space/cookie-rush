using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using DG.Tweening;

public class GameController : MonoBehaviour
{
    private int CookieCount;

    [Header("Points to be earned from each cookie")]
    public int cookiePoint = 10;

    [Header("Stars will be given according to the score received")]
    public float One_Star_Percent;
    public float Two_Star_Percent;
    public float Three_Star_Percent;

    [Header("Start time of the game after the first line is drawn")]
    public int waitCount;

    [Header("Other components")]
    public TextMeshProUGUI countDownText;
    public CookieSpawner cookieSpawner;

    internal int collectedCookies;
    internal int cookieScore;

    internal bool LastCookieHit;
    internal bool LastCookieActive;
    internal CircleCollider2D lastCookie;

    public UILevelManager _UIManager;

    public Canvas canvasBG;

    public float finishWaitTime = 5f;

    private AudioSource timerSound;

    internal int totalCookieCount;

    internal int lastScaleMilestone = 0;
    public Transform piggyBankTransform;
    internal int scaleMilestoneIndex = 0;
    [Header("Kumbara Büyüme Ayarı")]
    [Range(1, 50)]
    public int piggyGrowthPercentStep = 5;
    [Header("Kumbara Maksimum Boyutu")]
    public float piggyMaxScale = 1.5f;

    [Header("Yıldız Dolum UI")]
    public Image starFillImage;

    [Header("Star Transforms")]
    public Transform star1;
    public Transform star2;
    public Transform star3;

    private bool star1Scaled = false;
    private bool star2Scaled = false;
    private bool star3Scaled = false;

    private Tween piggyBreathTween;

    private Coroutine lastCookieTimeoutCoroutine;
    public float lastCookieTimeOutDuration = 5f;


    private void Awake()
    {
        collectedCookies = 0;
    }

    void Start()
    {
        totalCookieCount = cookieSpawner.cookieCount;

        countDownText.text = waitCount.ToString();

        SetCanvasSettings();

        timerSound = GameObject.Find("TimerSound").GetComponent<AudioSource>();

        FindObjectOfType<UISceneManager>().SetLevelNumberUI();

        StartPiggyBreathLoop();
    }

    private void LateUpdate()
    {
        if (LastCookieActive)
        {
            if (lastCookie != null && lastCookie.attachedRigidbody != null && lastCookie.attachedRigidbody.IsSleeping())
            {
                LastCookieActive = false;
                Invoke(nameof(FinishGameCalculate), finishWaitTime);
            }
        }
        UpdateStarFillUI();
    }

    private void UpdateStarFillUI()
    {
        if (starFillImage == null || totalCookieCount == 0) return;

        float fillPercent = (float)collectedCookies / (float)totalCookieCount;
        starFillImage.fillAmount = Mathf.Lerp(starFillImage.fillAmount, fillPercent, 0.1f);

        float percent = fillPercent * 100f;

        if (!star1Scaled && percent >= One_Star_Percent)
        {
            StartCoroutine(ScaleStar(star1));
            star1Scaled = true;
        }

        if (!star2Scaled && percent >= Two_Star_Percent)
        {
            StartCoroutine(ScaleStar(star2));
            star2Scaled = true;
        }

        if (!star3Scaled && percent >= Three_Star_Percent)
        {
            StartCoroutine(ScaleStar(star3));
            star3Scaled = true;
        }

    }

    public void StartPiggyBreathLoop()
    {
        if (piggyBankTransform == null) return;

        if (piggyBreathTween != null && piggyBreathTween.IsActive())
        {
            piggyBreathTween.Kill();
        }

        Vector3 baseScale = piggyBankTransform.localScale;
        Vector3 targetScale = baseScale * 1.02f;

        piggyBreathTween = piggyBankTransform
            .DOScale(targetScale, 1f)
            .SetLoops(-1, LoopType.Yoyo)
            .SetEase(Ease.InOutSine);
    }

    IEnumerator ScaleStar(Transform star, float scaleFactor = 1.2f)
    {
        Vector3 originalScale = star.localScale;
        Vector3 targetScale = originalScale * scaleFactor;

        float duration = 0.2f;
        float timer = 0f;

        while (timer < duration)
        {
            star.localScale = Vector3.Lerp(originalScale, targetScale, timer / duration);
            timer += Time.deltaTime;
            yield return null;
        }

        star.localScale = targetScale;

        timer = 0f;
        while (timer < duration)
        {
            star.localScale = Vector3.Lerp(targetScale, originalScale, timer / duration);
            timer += Time.deltaTime;
            yield return null;
        }

        star.localScale = originalScale;
    }


    public void FinishGameCalculate()
    {
        // if (lastCookie != null && lastCookie.attachedRigidbody != null && !lastCookie.attachedRigidbody.IsSleeping() && !LastCookieHit)
        // {
        //     LastCookieActive = true;
        //     return;
        // }

        float targetPercent = ((float)collectedCookies / (float)totalCookieCount) * 100f;
        cookieScore = collectedCookies * cookiePoint;

        if (targetPercent >= Three_Star_Percent)
        {
            _UIManager.SetStars(3, cookieScore);
            //FindObjectOfType<UISceneManager>().OpenChest();
        }
        else if (targetPercent >= Two_Star_Percent)
        {
            _UIManager.SetStars(2, cookieScore);
            //FindObjectOfType<UISceneManager>().OpenChest();
        }
        else if (targetPercent >= One_Star_Percent)
        {
            _UIManager.SetStars(1, cookieScore);
            //FindObjectOfType<UISceneManager>().OpenChest();
        }
        else
        {
            _UIManager.SetStars(0, 0);
        }
    }

    public IEnumerator StartCountDown()
    {
        timerSound.Play();
        while (waitCount > 0)
        {
            waitCount--;
            countDownText.text = waitCount.ToString();
            yield return new WaitForSeconds(1f);
        }
        if (waitCount == 0)
        {
            yield return new WaitForEndOfFrame();
            countDownText.gameObject.SetActive(false);
            cookieSpawner.StartSpawnCookies();
        }
        if (FindObjectOfType<DrawHandler>().drawPercentageText != null)
        {
            GameObject parent = FindObjectOfType<DrawHandler>().drawPercentageText.transform.parent.gameObject;
            if (parent != null)
                parent.SetActive(false);
        }
        yield return null;
    }

    internal void SetLastCookie(GameObject obj, bool isCookieActive)
    {
        lastCookie = obj.GetComponent<CircleCollider2D>();
        LastCookieActive = isCookieActive;

        if (lastCookieTimeoutCoroutine != null)
            StopCoroutine(lastCookieTimeoutCoroutine);
        lastCookieTimeoutCoroutine = StartCoroutine(ForceEndIfLastCookieStuck());
    }

    private void SetCanvasSettings()
    {
        if (canvasBG.renderMode != RenderMode.ScreenSpaceCamera)
        {
            canvasBG.renderMode = RenderMode.ScreenSpaceCamera;
        }

        canvasBG.worldCamera = Camera.main;
    }

    private IEnumerator ForceEndIfLastCookieStuck()
    {
        yield return new WaitForSeconds(lastCookieTimeOutDuration);

        if (!LastCookieHit) // Banka ulaşmadıysa
        {
            Debug.LogWarning("Last Cookie sahnede sıkıştı, oyun zorla bitiriliyor.");
            FinishGameCalculate();
        }
    }
}
