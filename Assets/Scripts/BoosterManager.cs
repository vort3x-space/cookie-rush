using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;
public class BoosterManager : MonoBehaviour
{
    [Header("Cookie Magnet Boost")]
    public int CookieMagnetCount;
    public float magnetRadius = 1f;
    private GameObject[] magnetCookies;
    public Transform cookieTargetBank;
    public TextMeshProUGUI cookiemagnettext;

    [Header("Obstacle Smash Boost")]
    public int ObstacleSmasherCount;
    private GameObject[] smashObstacles;
    private bool smahserActive = false;
    public TextMeshProUGUI obstaclesmashText;

    [Header("Extra Line Boost")]
    public int boostLineCount;
    public int extraLineCount = 10;
    public TextMeshProUGUI lineboostText;

    private AudioSource smashSound;
    private AudioSource magnetSound;
    private AudioSource extraLineSound;

    private ParticleSystem smashParticle;
    private ParticleSystem magnetParticle;

    //private ParticleSystem magnetButtonParticle;
    //private ParticleSystem extraLineButtonParticle;
    //private ParticleSystem smashButtonParticle;

    private void Awake()
    {
        if (magnetRadius == 0)
            magnetRadius = 1f;

        if (extraLineCount == 0)
            extraLineCount = 10;

        SetBoostCounts();
    }
    private void Start()
    {
        Invoke(nameof(StartSettings), .05f);
    }
    void StartSettings()
    {
        UpdateBoostCounts();
        FindSounds();
        FindParticles();
    }
    void FindParticles()
    {
        smashParticle = GameObject.Find("DestroyParticle").GetComponent<ParticleSystem>();
        magnetParticle = GameObject.Find("MagnetBoost").GetComponent<ParticleSystem>();
        //magnetButtonParticle = GameObject.Find("BoostIconParticleM").GetComponent<ParticleSystem>();
        //extraLineButtonParticle = GameObject.Find("BoostIconParticleE").GetComponent<ParticleSystem>();
        //smashButtonParticle = GameObject.Find("BoostIconParticleO").GetComponent<ParticleSystem>();
    }

    void FindSounds()
    {
        smashSound = GameObject.Find("DestroySound").GetComponent<AudioSource>();
        magnetSound = GameObject.Find("MagnetSound").GetComponent<AudioSource>();
        extraLineSound = GameObject.Find("DrawSound").GetComponent<AudioSource>();
    }

    private void Update()
    {
        if (Input.GetMouseButtonDown(0) && smahserActive)
        {
            Vector2 touchPosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            RaycastHit2D hit = Physics2D.Raycast(touchPosition, Vector2.zero);

            // Dokunulan noktadaki objenin yok edilebilir bir obje olup olmad���n� kontrol etme
            if (hit.collider != null)
            {
                GameObject touchedObject = hit.collider.gameObject;

                if (touchedObject.CompareTag("obstacle"))
                {
                    smashParticle.transform.position = touchPosition;
                    smashParticle.Play();
                    smashSound.Play();
                    Destroy(touchedObject);
                    smahserActive = false;
                    DeactiveSmasher();

                }
            }
        }
    }

    public void CookieMagnet(GameObject buttonObj)
    {
        if (CookieMagnetCount == 0)
            return;

        PlayButtonScaleEffect(buttonObj.transform);

        magnetCookies = GameObject.FindGameObjectsWithTag("cookie");

        //magnetButtonParticle.Play();
        magnetParticle.Play();
        magnetSound.Play();

        foreach (GameObject t in magnetCookies)
        {
            if (Vector3.Distance(t.transform.position, cookieTargetBank.position) < 15)
            {
                Collider2D col = t.GetComponent<Collider2D>();
                if (col != null)
                    col.enabled = true; // veya false → çifte trigger engellenir

                t.transform.DOMove(cookieTargetBank.position, 1f);
            }
        }

        CookieMagnetCount--;
        PlayerPrefs.DeleteKey("CookieMagnet");
        PlayerPrefs.SetInt("CookieMagnet", CookieMagnetCount);

        UpdateBoostCounts();
    }

    public void ObstacleSmasher(GameObject buttonObj)
    {
        if (ObstacleSmasherCount == 0)
            return;

        PlayButtonScaleEffect(buttonObj.transform);

        List<GameObject> smashpanel = new List<GameObject>();
        smashObstacles = GameObject.FindGameObjectsWithTag("smashpanel");

        //smashButtonParticle.Play();

        foreach (GameObject t in smashObstacles)
        {
            Transform[] tr = t.GetComponentsInChildren<Transform>(true);
            foreach (Transform transform in tr)
            {
                if (transform.gameObject.GetComponent<Image>() != null)
                {
                    transform.gameObject.SetActive(true);
                    smashpanel.Add(transform.gameObject);
                    Debug.Log(transform);
                }
            }
        }
        smahserActive = true;
        StartCoroutine(SetDrawStatus(false));

        ObstacleSmasherCount--;
        PlayerPrefs.DeleteKey("ObstacleSmash");
        PlayerPrefs.SetInt("ObstacleSmash", ObstacleSmasherCount);
        UpdateBoostCounts();
    }

    private void DeactiveSmasher()
    {
        smashObstacles = GameObject.FindGameObjectsWithTag("smashpanel");
        foreach (GameObject t in smashObstacles)
        {
            Transform[] tr = t.GetComponentsInChildren<Transform>(true);
            foreach (Transform transform in tr)
            {
                if (transform.gameObject.GetComponent<Image>() != null)
                {
                    transform.gameObject.SetActive(false);
                }
            }
        }

        StartCoroutine(SetDrawStatus(true));
    }

    public void LineBoost(GameObject buttonObj)
    {
        if (boostLineCount == 0)
            return;

        PlayButtonScaleEffect(buttonObj.transform);

        DrawHandler draw = FindObjectOfType<DrawHandler>();
        draw.touchCountLimit += extraLineCount;
        //extraLineButtonParticle.Play();
        extraLineSound.Play();
        draw.BoostSlider(extraLineCount);
        boostLineCount--;
        PlayerPrefs.DeleteKey("ExtraLine");
        PlayerPrefs.SetInt("ExtraLine", boostLineCount);
        UpdateBoostCounts();
    }

    private IEnumerator SetDrawStatus(bool active)
    {
        yield return new WaitForSeconds(.2f);

        FindObjectOfType<DrawHandler>().canDraw = active;

        yield return null;
    }

    private void UpdateBoostCounts()
    {
        cookiemagnettext.text = CookieMagnetCount.ToString();
        obstaclesmashText.text = ObstacleSmasherCount.ToString();
        lineboostText.text = boostLineCount.ToString();
    }

    void SetBoostCounts()
    {
        if (PlayerPrefs.HasKey("CookieMagnet"))
            CookieMagnetCount = PlayerPrefs.GetInt("CookieMagnet");

        if (PlayerPrefs.HasKey("ExtraLine"))
            boostLineCount = PlayerPrefs.GetInt("ExtraLine");

        if (PlayerPrefs.HasKey("ObstacleSmash"))
            ObstacleSmasherCount = PlayerPrefs.GetInt("ObstacleSmash");
    }

    private void PlayButtonScaleEffect(Transform buttonTransform)
    {
        buttonTransform.DOKill();
        buttonTransform.DOScale(1.15f, 0.1f).OnComplete(() =>
        {
            buttonTransform.DOScale(1f, 0.1f);
        });
    }
}
