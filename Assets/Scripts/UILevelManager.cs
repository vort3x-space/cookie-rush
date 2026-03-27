using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
public class UILevelManager : MonoBehaviour
{
    public GameObject winPanel;
    public GameObject losePanel;

    public List<GameObject> winStarCookies;
    public List<GameObject> LoseStarCookies;

    public TextMeshProUGUI scoreText;

    public TextMeshProUGUI collectedText;
    public GameController gameController;

    private GameObject drawableArea;
    private int cookieCount;

    private AudioSource clickSound;
    private void Start()
    {
        cookieCount = FindObjectOfType<CookieSpawner>().cookieCount;
        SetCollectedText();

        drawableArea = GameObject.Find("DrawableAreaIMG");
        if (!drawableArea.activeSelf) { drawableArea.SetActive(true); }

        clickSound = GameObject.Find("ClickSound").GetComponent<AudioSource>();
    }
    public void SetStars(int starCount, int score)
    {
        string currentLevelName = "Level_" + PlayerPrefs.GetInt("Level", 1);
        Debug.Log("SetStars çağrıldı. Star count: " + starCount);

        if (starCount > 0)
        {
            Debug.Log("InvokeChest çağrılıyor...");

            FindObjectOfType<UISceneManager>().InvokeChest();
            GameObject.Find("WinParticle").GetComponent<ParticleSystem>().Play();

            TinySauce.OnGameFinished(true, score, currentLevelName);
            Debug.Log($"TinySauce Finish - Win | Score: {score} | Level: {currentLevelName}");

            winPanel.SetActive(true);
        }
        else
        {
            GameObject.Find("FailParticle").GetComponent<ParticleSystem>().Play();

            TinySauce.OnGameFinished(false, score, currentLevelName);
            Debug.Log($"TinySauce Finish - Lose | Score: {score} | Level: {currentLevelName}");

            losePanel.SetActive(true);
        }

        for (int i = 0; i < winStarCookies.Count; i++)
        {
            if (i < starCount)
            {
                winStarCookies[i].SetActive(true);
                LoseStarCookies[i].SetActive(false);
            }
            else
            {
                winStarCookies[i].SetActive(false);
                LoseStarCookies[i].SetActive(true);
            }
        }

        scoreText.text = score.ToString();

        if (drawableArea.activeSelf)
        {
            drawableArea.SetActive(false);
        }
    }

    public void NextLevel()
    {
        clickSound.Play();
        if (PlayerPrefs.HasKey("Level"))
        {
            int level = PlayerPrefs.GetInt("Level");
            level++;
            PlayerPrefs.DeleteKey("Level");
            PlayerPrefs.SetInt("Level", level);
            FindObjectOfType<LevelManager>().LoadNextLevel();
        }
        else
        {
            PlayerPrefs.SetInt("Level", 1);
        }
        if (!drawableArea.activeSelf) { drawableArea.SetActive(true); }
    }

    public void ReturnToOne()
    {
        PlayerPrefs.DeleteKey("Level");
        RetryLevel();
    }

    public void RetryLevel()
    {
        clickSound.Play();
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
    public void BacktoMenu()
    {
        clickSound.Play();
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex - 1);
    }

    public bool DisableEnableDrawing()
    {
        if (winPanel.activeSelf)
        {
            return false;
        }
        else if (losePanel.activeSelf)
        {
            return false;
        }
        else { return true; }
    }

    public void SetCollectedText()
    {
        collectedText.text = gameController.collectedCookies + "/" + cookieCount;
    }
}
