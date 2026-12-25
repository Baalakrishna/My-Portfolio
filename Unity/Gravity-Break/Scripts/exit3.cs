using UnityEngine;

public class exit3 : MonoBehaviour
{
    public GameObject completeLevelUI;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            CompleteLevel();
        }
    }

    public void CompleteLevel()
    {
        completeLevelUI.SetActive(true);
        Time.timeScale = 0f; // Pause game (optional)
    }
}
