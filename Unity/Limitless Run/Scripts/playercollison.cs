using System.Collections;
using System.Collections.Generic;
using System.Xml.Serialization;
using UnityEngine;

public class playercollison : MonoBehaviour
{
    public Player_Movement movement;

    void OnCollisionEnter(Collision collisionInfo)
    {
        if(collisionInfo.collider.tag=="Obstacles")
        {
            movement.enabled = false;
            FindAnyObjectByType<GameManager>().endGame();
        }
    }
}
