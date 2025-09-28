using UnityEngine;
using TMPro;

public class InventoryUI : MonoBehaviour
{
    private TextMeshProUGUI coinText;
    private TextMeshProUGUI highScoreText;

    // Start is called before the first frame update
    void Start()
    {
        coinText = GetComponent<TextMeshProUGUI>();
    }

    public void UpdateCoinText(PlayerInventory playerInventory)
    {
        coinText.text = playerInventory.NumberOfCoins.ToString();
    }
    public void UpdateHighScoreDisplay()
    {
        highScoreText.text = $"High Score: {HighScoreManager.Instance.HighScore}";
    }
}
