using UnityEngine;
public class Player_Movement : MonoBehaviour
{
    public Rigidbody rb;
    public float fowardForce = 2000f;
    public float sidemove = 500f;


    void FixedUpdate()
    {
        rb.AddForce(0, 0, fowardForce * Time.deltaTime);
        if (Input.GetKey("d"))
        {
            rb.AddForce(sidemove * Time.deltaTime, 0, 0, ForceMode.VelocityChange);
        }
        if (Input.GetKey("a"))
        {
            rb.AddForce(-sidemove * Time.deltaTime, 0, 0, ForceMode.VelocityChange);
        }
        if (rb.position.y < -1f)
        {
            FindAnyObjectByType<GameManager>().endGame();
        }
    }
}