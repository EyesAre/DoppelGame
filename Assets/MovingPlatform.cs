using System;
using UnityEngine;

public class MovingPlatform : MonoBehaviour
{
    public float platformSpeed;
    private Vector3 originalPosition;
    [SerializeField] private bool movesUp;
    [SerializeField] private bool movesLeft;

    private bool MovingLeft;
    private bool MovingUp;
    [SerializeField] private float maxRight;
    [SerializeField] private float maxLeft;
    [SerializeField] private float maxUp;
    [SerializeField] private float maxDown;

    void Start()
    {
        originalPosition = transform.position;
        MovingLeft = false;
    }

    void Update()
    {
        float currentX = transform.position.x;
        float currentY = transform.position.y;

        if (movesLeft)
        {
            if (currentX>=(originalPosition.x + maxRight))
            {
                MovingLeft = true;
            }
            if (currentX<=(originalPosition.x + maxLeft))
            {
                MovingLeft = false;
            }

            if (MovingLeft)
            {
                transform.Translate(Vector3.left * platformSpeed * Time.deltaTime);
            }
            else
            {
                transform.Translate(Vector3.right * platformSpeed * Time.deltaTime);
            }
        }
        if (movesUp)
        {
            if (currentY>=(originalPosition.y + maxUp))
            {
                MovingUp = false;
            }
            if (currentY<=(originalPosition.y + maxDown))
            {
                MovingUp = true;
            }

            if (MovingUp)
            {
                transform.Translate(Vector3.up * platformSpeed * Time.deltaTime);
            }
            else
            {
                transform.Translate(Vector3.down * platformSpeed * Time.deltaTime);
            }
        }
        
    }
}
