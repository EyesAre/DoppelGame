using System;
using System.Collections;
using UnityEngine;

public class WaterScript : MonoBehaviour
{
    public bool inWater;
    public PlayerMovement player1;
    public PlayerMovement player2;
    private PlayerMovement currentPlayer;
    public PlayerManaging playerManager;
    public int Countdown;
    void Start()
    {
        inWater = false;
    }
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            currentPlayer.moveSpeed = 3f;
            currentPlayer.jumpSpeed = 3f;

            Rigidbody2D rb = currentPlayer.GetComponent<Rigidbody2D>();
            rb.gravityScale = 0.5f;

            inWater = true;

            if (Countdown > 0)
            {
                StartCoroutine("Timer");
            }
        }
    }

    IEnumerator Timer()
    {
        while (Countdown > 0 && inWater)
        {
            yield return new WaitForSecondsRealtime(1F);
            Countdown = Countdown - 1;
        }
        if (inWater)
        {
            currentPlayer.KillPlayer();
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            currentPlayer.moveSpeed = currentPlayer.originalMoveSpeed;
            currentPlayer.jumpSpeed = currentPlayer.originalJumpSpeed;

            Rigidbody2D rb = currentPlayer.GetComponent<Rigidbody2D>();

            rb.gravityScale = 1.5f;

            inWater = false;
        }
    }

    void Update()
    {
        if (playerManager.player1On)
        {
            currentPlayer = player1;
        }
        else
        {
            currentPlayer = player2;
        }
    }
}
