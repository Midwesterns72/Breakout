using UnityEngine;
using TMPro;

public class LifeManager : MonoBehaviour
{
    public TextMeshProUGUI lifeText;

    public float lives = 3f;

    public void Start()
    {
        lifeText.text = " Lives: " + lives;
    }
    public void LoseLife()
    {
        lives -= 1;

        lifeText.text = " Lives: " + lives;
    }
}