
using UnityEngine;
using TMPro;

public class CoinManager : MonoBehaviour
{
    public static CoinManager Instance;

    public int coinsCollected = 0;
    public int coinsNeeded = 10;

    public TMP_Text coinText;

    private void Awake()
    {
        Instance = this;
        UpdateUI();
    }

    public void CollectCoin()
    {
        coinsCollected++;
        UpdateUI();

        if (coinsCollected >= coinsNeeded)
        {
            Debug.Log("All coins collected!");
        }
    }

    private void UpdateUI()
    {
        coinText.text = coinsCollected + "/" + coinsNeeded;
    }
}
