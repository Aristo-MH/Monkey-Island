using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class Exit : MonoBehaviour
{
    public CanvasGroup playAgain;

    public TMP_Text text;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playAgain.alpha = 0;
        playAgain.interactable = false;
    }

    // Update is called once per frame
    void Update()
    {
    
    }

    // public void CheckWin()
    // {
    //     if(ScoreManager.instance.enemyCount <= 0)
    //     {
    //         text.text = "You Win!";
    //         playAgain.alpha = 1;
    //         playAgain.interactable = true;
    //         Time.timeScale = 0;
    //     }
    // }

    public void Win()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void BackToMenu()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene("Main Menu");
    }

    public void Resume()
    {
        UIManager.Instance.Resume();
    }
}
