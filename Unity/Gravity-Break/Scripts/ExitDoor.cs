using UnityEngine;


public class ExitDoor : MonoBehaviour
{
    public ScriptContoller controller;
    public float delayTime = 0;   // you can set this in the Inspector

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && controller != null)
        {
            StartCoroutine(DelayNextLevel());
        }
    }

    private System.Collections.IEnumerator DelayNextLevel()
    {
        yield return new WaitForSeconds(delayTime);
        controller.NextLevel();
    }
}
