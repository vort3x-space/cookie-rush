using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class LoadingSlider : MonoBehaviour
{
    public float fillDuration = 4f;
    public TMP_Text progressText;

    void Start()
    {
        if (progressText != null)
            progressText.text = "Loading... %0";

        StartCoroutine(FillProgressBar());
    }

    IEnumerator FillProgressBar()
    {
        float timer = 0f;

        while (timer < fillDuration)
        {
            float fillAmount = timer / fillDuration;

            if (progressText != null)
            {
                int percent = Mathf.Clamp(Mathf.RoundToInt(fillAmount * 100f), 0, 100);
                progressText.text = "Loading... " + "%" + percent;
            }

            timer += Time.deltaTime;
            yield return null;
        }

        if (progressText != null)
            progressText.text = "Loading... %100";

        gameObject.SetActive(false);
    }
}
