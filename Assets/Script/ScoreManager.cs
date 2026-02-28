using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    public TMP_Text EnemyText;

    public int enemyCount = 5;

    public static ScoreManager instance;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        EnemyText.text = "5/5";
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void UpdateEnemyCount()
    {
        enemyCount--;
        EnemyText.text = enemyCount.ToString() + "/5";
        if(enemyCount <= 0)
        {
            GameManager.Instance.GameOver("You Win!");
        }
    }
}
