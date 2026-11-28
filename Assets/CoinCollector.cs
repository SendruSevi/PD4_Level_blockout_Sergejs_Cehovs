
using UnityEngine;

public class CoinCollector : MonoBehaviour
{
    public int coins = 0;
    public int coinsNeeded = 10;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Coin"))
        {
            coins++;
            Destroy(other.gameObject);
        }
    }

    private void OnGUI()
    {
        GUIStyle style = new GUIStyle();
        style.fontSize = 30;
        style.fontStyle = FontStyle.Bold;
        style.normal.textColor = Color.white;

        GUI.Label(
            new Rect(20, 20, 200, 50),
            coins + "/" + coinsNeeded,
            style
        );
    }
}
