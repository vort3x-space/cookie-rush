using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.Audio;
using TMPro;
using DG.Tweening;
public class UISceneManager : MonoBehaviour
{
    public Slider VoiceMix, MusicMix;
    public AudioMixer audioMixer;

    public bool isMainMenu;
    public TextMeshProUGUI LevelText;

    public GameObject UISettingsPanel;
    public GameObject buttonPanel;
    public GameObject ChestPanel;

    public List<GameObject> levelNumbers;
    private int levelNum;

    public GameObject chest;

    internal bool canOpenChest;
    public Button CloseChestButton;

    private void Start()
    {
        if (isMainMenu)
        {
            if (PlayerPrefs.HasKey("Level"))
            {
                LevelText.text = "Level - " + PlayerPrefs.GetInt("Level").ToString();
            }
            else
            {
                LevelText.text = "Level - 1";
            }
        }
        SetLevelText();
        SetVoice();
        SetMusic();

        if (!isMainMenu)
        {
            DelayedSetLevelNumberUI();
        }

        /*ChestScaleAnimation(); */
    }

    private void SetLevelText()
    {
        if (LevelText == null) return;

        int level = PlayerPrefs.HasKey("Level") ? PlayerPrefs.GetInt("Level") : 1;
        LevelText.text = "Level - " + level;
    }

    public void RestartLevel()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private void SetVoice()
    {
        float fMaster = 0;

        if (PlayerPrefs.HasKey("mMaster"))
        {
            fMaster = PlayerPrefs.GetFloat("mMaster");
        }
        VoiceMix.value = fMaster;
        audioMixer.SetFloat("mMaster", fMaster);
    }
    private void SetMusic()
    {
        float fMusic = 0;

        if (PlayerPrefs.HasKey("mMusic"))
        {
            fMusic = PlayerPrefs.GetFloat("mMusic");
        }
        MusicMix.value = fMusic;
        audioMixer.SetFloat("mMusic", fMusic);
    }

    public void ChangeVoiceSettings()
    {
        float fMaster = VoiceMix.value;

        if (PlayerPrefs.HasKey("mMaster"))
        {
            PlayerPrefs.DeleteKey("mMaster");
            PlayerPrefs.SetFloat("mMaster", fMaster);
        }
        else
        {
            PlayerPrefs.SetFloat("mMaster", fMaster);
        }
        audioMixer.SetFloat("mMaster", fMaster);
    }
    public void ChangeMusicSettings()
    {
        float fMusic = MusicMix.value;

        if (PlayerPrefs.HasKey("mMusic"))
        {
            PlayerPrefs.DeleteKey("mMusic");
            PlayerPrefs.SetFloat("mMusic", fMusic);
        }
        else
        {
            PlayerPrefs.SetFloat("mMusic", fMusic);
        }
        audioMixer.SetFloat("mMusic", fMusic);
    }

    public void GoToMainLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }

    public void BacktoMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex - 1);
    }

    public bool DisableEnableDrawing()
    {
        if (UISettingsPanel.activeSelf)
        {
            return false;
        }
        else { return true; }
    }

    public void OpenClosePanelsOnLevel(bool isActive)
    {
        if (!isActive)
        {
            if (buttonPanel.activeSelf)
            {
                buttonPanel.SetActive(isActive);
            }
        }
        else
        {
            if (!buttonPanel.activeSelf)
            {
                buttonPanel.SetActive(isActive);
            }

        }

    }

    public void DelayedSetLevelNumberUI(float delay = 0.3f)
    {
        StartCoroutine(WaitAndSetLevelNumberUI(delay));
    }

    private IEnumerator WaitAndSetLevelNumberUI(float delay)
    {
        yield return new WaitForSeconds(delay);
        SetLevelNumberUI();
    }

    public void SetLevelNumberUI()
    {
        GameObject currentLevel = GameObject.Find("Level " + PlayerPrefs.GetInt("Level") + "(Clone)");

        if (currentLevel == null)
        {
            Debug.LogWarning("Aktif Level prefabı bulunamadı!");
            return;
        }

        Transform levelNumberParent = currentLevel.transform.Find("LevelCanvas/WinPanel/BG/LevelIntPanel/LevelNumber");

        if (levelNumberParent == null)
        {
            Debug.LogWarning("LevelNumber objesi prefab içinde bulunamadı!");
            return;
        }

        levelNumbers = new List<GameObject>();
        foreach (Transform child in levelNumberParent)
        {
            levelNumbers.Add(child.gameObject);
        }

        int currentLevelValue = PlayerPrefs.GetInt("Level", 1);
        int mod = currentLevelValue % 5;
        int index = (mod == 0) ? 4 : mod - 1;

        ChangeNumberUI(index);
        UpdateLevelNumUI(index);
        canOpenChest = index == 4;
    }


    private void ChangeNumberUI(int index)
    {
        for (int i = 0; i < levelNumbers.Count; i++)
        {
            if (i == index)
            {
                levelNumbers[i].transform.GetChild(1).gameObject.SetActive(false);
            }
            else
            {
                levelNumbers[i].transform.GetChild(1).gameObject.SetActive(true);
            }
        }
    }

    private void OpenChest()
    {
        ChestPanel.SetActive(true);
        StartCoroutine(EnableCloseButtonAfterDelay(4f));

        ChestHandler chestHandler = ChestPanel.GetComponent<ChestHandler>();
        if (chestHandler != null)
        {
            Debug.Log("ChestHandler bulundu, GivePrice çağrılıyor...");
            chestHandler.GivePrice();
        }
        else
        {
            Debug.LogWarning("ChestHandler bulunamadı!");
        }
    }

    private IEnumerator EnableCloseButtonAfterDelay(float delay)
    {
        if (CloseChestButton != null)
            CloseChestButton.gameObject.SetActive(false);

        yield return new WaitForSeconds(delay);

        if (CloseChestButton != null)
            CloseChestButton.gameObject.SetActive(true);
    }

    public void CloseChestPanel()
    {
        ChestPanel.SetActive(false);
    }

    internal void InvokeChest()
    {
        int currentLevel = PlayerPrefs.GetInt("Level", 1);
        Debug.Log("InvokeChest çağrıldı, Level: " + currentLevel);

        if (currentLevel % 5 == 0)
        {
            Debug.Log("InvokeChest şart sağlandı, OpenChest 1s sonra çağrılacak");

            Invoke("OpenChest", 1f);
        }
    }

    void UpdateLevelNumUI(int index)
    {
        int startlevelIndex = PlayerPrefs.GetInt("Level") - index;
        TextMeshProUGUI[] txt;
        txt = levelNumbers[0].GetComponentsInChildren<TextMeshProUGUI>();
        foreach (TextMeshProUGUI t in txt)
        {
            t.text = startlevelIndex.ToString();
        }
        txt = levelNumbers[1].GetComponentsInChildren<TextMeshProUGUI>();
        foreach (TextMeshProUGUI t in txt)
        {
            t.text = (startlevelIndex + 1).ToString();
        }
        txt = levelNumbers[2].GetComponentsInChildren<TextMeshProUGUI>();
        foreach (TextMeshProUGUI t in txt)
        {
            t.text = (startlevelIndex + 2).ToString();
        }
        txt = levelNumbers[3].GetComponentsInChildren<TextMeshProUGUI>();
        foreach (TextMeshProUGUI t in txt)
        {
            t.text = (startlevelIndex + 3).ToString();
        }
        txt = levelNumbers[4].GetComponentsInChildren<TextMeshProUGUI>();
        foreach (TextMeshProUGUI t in txt)
        {
            t.text = (startlevelIndex + 4).ToString();
        }
    }

    public void ToggleSettingsPanel()
    {
        bool isActive = !UISettingsPanel.activeSelf;
        UISettingsPanel.SetActive(isActive);

        Time.timeScale = isActive ? 0f : 1f;
    }
    public void CloseSettingsPanel()
    {
        UISettingsPanel.SetActive(false);
        Time.timeScale = 1f;
    }
}

