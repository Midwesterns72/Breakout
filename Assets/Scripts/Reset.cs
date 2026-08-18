using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Reset : MonoBehaviour
{
    public GameObject ball;

    public void resetBall()
    {
        ball.transform.position = new Vector2(ball.transform.position.x, -10f);
    }
}
