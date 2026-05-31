using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    public int totalCoins = 3;
    public int coinsCollected = 0;

    void Awake()
    {
        instance = this;
    }

    public void CollectCoin()
    {
        coinsCollected++;
        Debug.Log("Coins: " + coinsCollected + "/" + totalCoins);
        if (coinsCollected >= totalCoins)
        {
            Debug.Log("YOU WIN!");
        }
    }
}