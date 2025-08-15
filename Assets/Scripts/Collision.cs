using UnityEngine;

public class Collision : MonoBehaviour
{
    private LifeManager lifeManager;
    private ScoreManager scoreManager;

    void Start()
    {
        lifeManager = FindObjectOfType<LifeManager>();
        scoreManager = FindObjectOfType<ScoreManager>();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Ground"))
        {
            Debug.Log("Ball hit the floor!");
            lifeManager.LoseLife();
        }
        else if (collision.collider.CompareTag("SS"))
        {
            Debug.Log("Ball hit the SS!");
            if (scoreManager != null)
            {
                scoreManager.AddScore(10);
            }
        }
    }
}
