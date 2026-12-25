using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float speed = 8f;

    void Update()
    {
        float h = Input.GetAxis("Horizontal");
        Vector3 move = new Vector3(h, 0, 0);

        transform.Translate(move * speed * Time.deltaTime);
    }
}
