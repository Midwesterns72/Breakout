using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    public TextMeshProUGUI scoreText;
    public GameObject win;

    public float score = 0f;

    public void Start()
    {
        scoreText.text = "Score: " + score;
    }

    public void AddScore()
    {
        score += 1;

        scoreText.text = "Score: " + score;
        if (score >= 45)
        {
            win.SetActive(true);
            Time.timeScale = 0f;
        }
    }
}