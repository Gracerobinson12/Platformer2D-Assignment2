using UnityEngine;
using UnityEngine.SceneManagement;

public class GoalZone : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D col)
    {
        if (col.CompareTag("Player"))
        {
            if (GameManager.instance.coinsCollected >= GameManager.instance.totalCoins)
            {
                Debug.Log("LEVEL COMPLETE!");
                SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            }
        }
    }
}