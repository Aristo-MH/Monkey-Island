using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public CanvasGroup playAgain;

    public TMP_Text text;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            // DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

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

    public void GameOver(string message = "Game Over!")
    {
        Debug.Log("Game Over!");
        text.text = message;
        playAgain.alpha = 1;
        playAgain.interactable = true;
        Time.timeScale = 0;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
}
