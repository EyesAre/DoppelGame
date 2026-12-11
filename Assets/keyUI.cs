using UnityEngine;
using TMPro;

public class keyUI : MonoBehaviour
{
    [SerializeField] private TMP_Text CoinText;
    [SerializeField] private TMP_Text KeyText;

    public int keys = 0;
    public int coins = 0;
    public PlayerHealth player1;
    public PlayerHealth player2;
    public PlayerManaging players;


    void OnEnable()
    {
        ItemCollectScript.OnItemCollected += DisplayCollected;
    }

    void OnDisable()
    {
        ItemCollectScript.OnItemCollected -= DisplayCollected;
    }

    void DisplayCollected(int IncrementValue, CollectibleType collectible)
    {
        if (collectible == CollectibleType.key)
        {
            keys += IncrementValue;
            KeyText.text = "Keys: " + keys;
        }
        if (collectible == CollectibleType.coin)
        {
            coins += IncrementValue;
            CoinText.text = "Coins: " + coins;
        }
        if (collectible == CollectibleType.healthPickup)
        {
            if (players.player1On)
            {
                player1.TakeDamage(-IncrementValue);
            }
            else
            {
                player2.TakeDamage(-IncrementValue);
            }
        }
    }
}
