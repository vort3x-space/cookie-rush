using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;

public class DrawHandler : MonoBehaviour
{
    [SerializeField] GameObject line;

    private GameObject currentLine;
    public GameObject drawPen;
    private LineRenderer lineRenderer;
    private EdgeCollider2D edgeCollider;
    private bool isGameStarted = false;
    public int touchCountLimit = 100;
    private int touchLimit;
    public TMP_Text drawPercentageText;
    public GameObject drawableBankIMG;


    [HideInInspector] public List<Vector2> touchPos;

    public GameController gameController;

    private UILevelManager _UILevelManager;
    private UISceneManager _UISceneManager;

    private Vector2 topLeftCorner;
    private Vector2 bottomRightCorner;
    public RectTransform targetImage;

    private GameObject UIPanelSettings;

    internal bool canDraw;

    private AudioSource drawSound;

    bool firstDraw;
    private void Start()
    {
        SetDrawableArea();
        canDraw = true;
        firstDraw = true;
        touchLimit = touchCountLimit;

        _UISceneManager = FindObjectOfType<UISceneManager>();
        _UILevelManager = FindObjectOfType<UILevelManager>();

        UIPanelSettings = _UISceneManager.UISettingsPanel;

        drawSound = GameObject.Find("DrawSound").GetComponent<AudioSource>();

        if (drawableBankIMG == null)
        {
            foreach (Transform t in FindObjectsOfType<Transform>())
            {
                if (t.name == "DrawableAreaBankIMG" && t.parent != null && t.parent.name == "Bank")
                {
                    drawableBankIMG = t.gameObject;
                    break;
                }
            }
        }

        if (drawPercentageText != null)
            drawPercentageText.text = "%100";

    }

    void Update()
    {
        if (IsPointerOverUI() || UIPanelSettings.activeSelf || !canDraw)
            return;

        if (Input.GetMouseButtonDown(0) && firstDraw && IsWithinDrawingBounds(Camera.main.ScreenToWorldPoint(Input.mousePosition)))
        {
            firstDraw = false;
            CreateLine();
        }

        if (Input.GetMouseButton(0) && !firstDraw && IsWithinDrawingBounds(Camera.main.ScreenToWorldPoint(Input.mousePosition)))
        {
            if (touchCountLimit <= 0)
            {
                ForceStopDrawing();
                return;
            }

            Vector2 tPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            if (Vector2.Distance(tPos, touchPos[touchPos.Count - 1]) > .1f)
            {
                UpdateLine(tPos);
            }
        }
        else
        {
            ForceStopDrawing();
        }
    }

    void ForceStopDrawing()
    {
        if (!firstDraw)
        {
            firstDraw = true;
            drawPen.transform.position = new Vector3(0, 50, 0);
            _UISceneManager.OpenClosePanelsOnLevel(true);
        }
    }

    void CreateLine()
    {
        currentLine = Instantiate(line, Vector3.zero, Quaternion.identity);
        currentLine.transform.parent = gameObject.transform;
        lineRenderer = currentLine.GetComponent<LineRenderer>();
        edgeCollider = currentLine.GetComponent<EdgeCollider2D>();

        touchPos.Clear();

        touchPos.Add(Camera.main.ScreenToWorldPoint(Input.mousePosition));

        drawPen.transform.position = touchPos[touchPos.Count - 1];

        lineRenderer.SetPosition(0, touchPos[0]);

        edgeCollider.points = touchPos.ToArray();

        _UISceneManager.OpenClosePanelsOnLevel(false);

        if (!isGameStarted)
        {
            isGameStarted = true;
            gameController.StartCoroutine(gameController.StartCountDown());
        }


        if (!drawSound.isPlaying)
            drawSound.Play();
    }

    void UpdateLine(Vector2 pos)
    {
        if (touchCountLimit == 0)
            return;

        touchPos.Add(pos);
        lineRenderer.positionCount++;
        touchCountLimit--;
        UpdateSlider();

        lineRenderer.SetPosition(lineRenderer.positionCount - 1, pos);
        edgeCollider.points = touchPos.ToArray();

        drawPen.transform.position = touchPos[touchPos.Count - 1];

        if (!drawSound.isPlaying)
            drawSound.Play();

        _UISceneManager.OpenClosePanelsOnLevel(false);
    }

    public void UpdateSlider()
    {
        float remainingRatio = (float)touchCountLimit / (float)touchLimit;
        int percent = Mathf.Clamp(Mathf.RoundToInt(remainingRatio * 100f), 0, 100);

        if (drawPercentageText != null)
            drawPercentageText.text = "%" + percent.ToString();
    }

    public void BoostSlider(int increase)
    {
        touchCountLimit = Mathf.Min(touchCountLimit + increase, touchLimit);
        UpdateSlider();
    }
    private void OnDisable()
    {
        if (drawPen != null)
        {
            drawPen.SetActive(false);
        }

        // if (sliderImage != null && sliderImage.gameObject != null && sliderImage.transform.parent != null)
        // {
        //     GameObject parentObj = sliderImage.transform.parent.gameObject;
        //     if (parentObj != null)
        //     {
        //         parentObj.SetActive(false);
        //     }
        // }

        if (targetImage != null && targetImage.gameObject != null)
        {
            targetImage.gameObject.SetActive(false);
        }

        if (drawableBankIMG != null && drawableBankIMG.activeSelf)
        {
            drawableBankIMG.SetActive(false);
        }
    }
    private void OnEnable()
    {
        if (!drawPen.activeSelf)
        {
            drawPen.SetActive(true);
        }
        // if (!sliderImage.gameObject.transform.parent.gameObject.activeSelf)
        // {
        //     sliderImage.gameObject.transform.parent.gameObject.SetActive(false);
        // }
        if (targetImage != null)
        {
            targetImage.gameObject.SetActive(true);
        }
    }

    private bool IsWithinDrawingBounds(Vector2 position)
    {
        return position.x >= topLeftCorner.x && position.x <= bottomRightCorner.x &&
               position.y <= topLeftCorner.y && position.y >= bottomRightCorner.y;
    }

    bool IsPointerOverUI()
    {
        EventSystem eventSystem = EventSystem.current;
        return eventSystem != null && eventSystem.IsPointerOverGameObject();
    }

    void SetDrawableArea()
    {
        targetImage = GameObject.Find("DrawableAreaIMG").GetComponent<RectTransform>();

        Vector3[] corners = new Vector3[4];
        targetImage.GetWorldCorners(corners);

        topLeftCorner = corners[1];
        bottomRightCorner = corners[3];
    }
}
