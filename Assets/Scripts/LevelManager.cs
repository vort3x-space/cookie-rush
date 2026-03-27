using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour
{
    [SerializeField] private List<GameObject> LevelPrefabs;
    private GameObject currentLevel;
    public GameObject ChestPanel;

    private void Start()
    {
        if (PlayerPrefs.HasKey("Level"))
        {
            int levelIndex = PlayerPrefs.GetInt("Level") - 1;
            string currentLevelName = "Level_" + (levelIndex + 1);

            TinySauce.OnGameStarted(currentLevelName);
            Debug.Log($"TinySauce Start | Level: {currentLevelName}");

            currentLevel = Instantiate(LevelPrefabs[levelIndex]);
            currentLevel.transform.parent = gameObject.transform;
        }
        else
        {
            currentLevel = Instantiate(LevelPrefabs[0]);
            currentLevel.transform.parent = gameObject.transform;
            PlayerPrefs.SetInt("Level", 1);

            TinySauce.OnGameStarted("Level_1");
            Debug.Log("TinySauce Start | Level: Level_1");
        }

        SetCameraForLevel(currentLevel);
    }

    public void LoadNextLevel()
    {
        GameObject[] cookies = GameObject.FindGameObjectsWithTag("cookie");
        foreach (GameObject ck in cookies)
            Destroy(ck);

        int levelIndex = PlayerPrefs.GetInt("Level") - 1;
        Destroy(currentLevel);

        if (ChestPanel.activeSelf)
        {
            ChestPanel.SetActive(false);
        }

        currentLevel = Instantiate(LevelPrefabs[levelIndex]);
        currentLevel.transform.parent = gameObject.transform;

        SetCameraForLevel(currentLevel);

        string currentLevelName = "Level_" + (levelIndex + 1);
        TinySauce.OnGameStarted(currentLevelName);
        Debug.Log($"TinySauce Start (Next Level) | Level: {currentLevelName}");
    }

    private void SetCameraForLevel(GameObject levelInstance)
    {
        LevelSettings settings = levelInstance.GetComponent<LevelSettings>();
        if (settings != null)
        {
            Camera.main.orthographicSize = settings.cameraSize;
        }
        else
        {
            Debug.LogWarning("no LevelSettings found on this level.");
        }
    }

}
