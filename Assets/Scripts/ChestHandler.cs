using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class ChestHandler : MonoBehaviour
{
    public List<PriceBoost> priceBoosts = new List<PriceBoost>();

    private Sprite cookieMagnetIMG;
    private Sprite extraLineIMG;
    private Sprite obstacleSmashIMG;

    public Image priceIMG;

    private void Awake()
    {
        // Sprite'ları Resources klasöründen dinamik olarak yükle
        cookieMagnetIMG = Resources.Load<Sprite>("Sprites/cookieMagnet");
        extraLineIMG = Resources.Load<Sprite>("Sprites/extraLine");
        obstacleSmashIMG = Resources.Load<Sprite>("Sprites/obstacleSmash");

        Debug.Log("cookieMagnetIMG: " + (cookieMagnetIMG != null));
        Debug.Log("extraLineIMG: " + (extraLineIMG != null));
        Debug.Log("obstacleSmashIMG: " + (obstacleSmashIMG != null));
    }

    // private void OnEnable()
    // {
    //     GivePrice();
    // }

    public void GivePrice()
    {
        foreach (PriceBoost price in priceBoosts)
        {
            if (PlayerPrefs.GetInt("Level") == price.LevelNumber)
            {
                if (price.CookieMagnet)
                {
                    priceIMG.sprite = cookieMagnetIMG;
                    SetPlayerPrefCount("CookieMagnet");
                }
                else if (price.ExtraLine)
                {
                    priceIMG.sprite = extraLineIMG;
                    SetPlayerPrefCount("ExtraLine");
                }
                else if (price.ObstacleSmash)
                {
                    priceIMG.sprite = obstacleSmashIMG;
                    SetPlayerPrefCount("ObstacleSmash");
                }
                break;
            }
        }

        // Ek loglama:
        Debug.Log("Assigned Sprite: " + (priceIMG.sprite != null ? priceIMG.sprite.name : "NULL"));
    }

    private void SetPlayerPrefCount(string key)
    {
        if (!PlayerPrefs.HasKey(key))
        {
            PlayerPrefs.SetInt(key, 1);
        }
        else
        {
            int newCount = PlayerPrefs.GetInt(key) + 1;
            PlayerPrefs.SetInt(key, newCount);
        }
    }
}



[System.Serializable]
public class PriceBoost
{
    public bool CookieMagnet;
    public bool ExtraLine;
    public bool ObstacleSmash;

    public int LevelNumber;
}