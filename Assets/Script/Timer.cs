using UnityEngine;
using TMPro;
using System.Collections;
using System.Collections.Generic;

public class Timer : MonoBehaviour
{
    public int timeLimit = 10;

    public TMP_Text timerText;

    float currentTime;

    Coroutine timerCoroutine;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentTime = timeLimit;
        StartTimer();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void StartTimer()
    {
        if (timerCoroutine != null)
        {
            StopCoroutine(timerCoroutine);
        }
        timerCoroutine = StartCoroutine(Countdown());
    }

    IEnumerator Countdown()
    {
        while (currentTime > 0)
        {
            currentTime -= Time.deltaTime;
            UpdateUI();
            yield return null;
        }

        currentTime = 0;
        UpdateUI();
        GameManager.Instance.GameOver();
    }

    void UpdateUI()
    {
        if (timerText != null)
        {
            int min = (int)(currentTime / 60);
            int sec = (int)(currentTime % 60);
            timerText.text = $"{min:00}:{sec:00}";
        }
    }
}
