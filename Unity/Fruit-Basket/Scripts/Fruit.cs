using UnityEngine;

public class Fruit : MonoBehaviour
{
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            ScoreManager.instance.AddMiss();
            Destroy(gameObject);
        }

        if (collision.gameObject.CompareTag("Player"))
        {
            ScoreManager.instance.AddScore();
            Destroy(gameObject);
        }
    }
}
