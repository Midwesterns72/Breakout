using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Ball : MonoBehaviour
{
    public float speed = 5f;
    public GameObject gameOver;
    private float life = 3f;

    Rigidbody2D rb;
    LifeManager lifeManager;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        lifeManager = FindObjectOfType<LifeManager>();

        life = 3f;
        StartCoroutine(LaunchBall());
    }

    void Update () 
    {

        if (transform.position.y < -7)
        {
            life--;
            if (life <= 0)
            {
                gameOver.SetActive(true);
                
            }
            else
            {
                lifeManager.LoseLife();

                transform.position = new Vector2(0f, -3f);
                rb.velocity = Vector2.zero;

                StartCoroutine(LaunchBall());
            }
        }
    }

    IEnumerator LaunchBall()//This causes the code to pause
    {
        yield return new WaitForSeconds(1f);//Pauses Coroutine until what follows has finished, in this case, the seconds

        rb.velocity = new Vector2(1f, 1f).normalized * speed;//This happens after the alloted time
    }
}