using UnityEngine;
using TMPro;

public class InventoryManager : MonoBehaviour
{
    public TMP_Text inventoryText;

    public int itemCount = 0;

    public static InventoryManager instance;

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
        itemCount = 0;
        UpdateInventoryText();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void AddItem()
    {
        itemCount += 5;
        UpdateInventoryText();
    }

    public void UseItem()
    {
        if (itemCount > 0)
        {
            itemCount--;
            UpdateInventoryText();
        }
    }

    void UpdateInventoryText()
    {
        inventoryText.text = itemCount.ToString();
    }
}
