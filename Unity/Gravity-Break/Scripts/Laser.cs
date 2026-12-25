using UnityEngine;

public class LaserBlink : MonoBehaviour
{
    public float onTime = 1f;
    public float offTime = 1f;

    private SpriteRenderer sr;
    private Collider2D col;

    private void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        col = GetComponent<Collider2D>();
        StartCoroutine(BlinkRoutine());
    }

    System.Collections.IEnumerator BlinkRoutine()
    {
        while (true)
        {
            sr.enabled = true;
            col.enabled = true;
            yield return new WaitForSeconds(onTime);

            sr.enabled = false;
            col.enabled = false;
            yield return new WaitForSeconds(offTime);
        }
    }
}
