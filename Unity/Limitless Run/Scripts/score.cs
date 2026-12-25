using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class score : MonoBehaviour
{
    public Transform player;
    [SerializeField] private TextMeshProUGUI scoreText;

    // Update is called once per frame
    void Update()   
    {
        scoreText.text = player.position.z.ToString("0");
    }
}
