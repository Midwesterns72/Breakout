using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PaddlePhysics : MonoBehaviour
{

    public float moveSpeed = 8f;
    public float minX = -7f;
    public float maxX = 7f;
    void Update()
    {
        float x = Input.GetAxisRaw("Horizontal");

        Vector2 direction = new Vector2 (x, 0);
        transform.Translate(direction * moveSpeed * Time.deltaTime);

        float clampedX = Mathf.Clamp(transform.position.x, minX, maxX);
        transform.position = new Vector2(clampedX, transform.position.y);
    }
}
