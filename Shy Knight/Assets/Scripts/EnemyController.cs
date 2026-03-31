using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyController : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 2f;
    [SerializeField] private float distance = 5f;
    
    private Vector3 startPos;
    private bool moveRight = true;

    // Start is called before the first frame update
    void Start()
    {
        startPos = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        float leftBound = startPos.x - distance;
        float rightBound = startPos.x + distance;

        if (moveRight) {
            transform.Translate((Vector2.right * moveSpeed) * Time.deltaTime);

            if(transform.position.x >= rightBound)
            {
                moveRight = false;
                Flip();

            }
        }else
        {
            transform.Translate((Vector2.left * moveSpeed * Time.deltaTime));

            if(transform.position.x <= leftBound)
            {
                moveRight = true;
                Flip();
            }
        }
    }

    private void Flip()
    {
        Vector3 scaler = transform.localScale;
        scaler.x *= -1;
        transform.localScale = scaler;
    }

}
