using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class PlayerManaging : MonoBehaviour
{
    public PlayerMovement player1;
    public PlayerMovement player2;

    public GameObject Player1;
    public GameObject Player2;
    public GameObject LeftFace;

    public GameObject deathScreen;
    [SerializeField] private GameObject pauseScreen;

    public bool player1On;
    public bool player2On;


    [SerializeField] private FinalKeysScript keys;

    public Vector2 originalPosition;

    [SerializeField] private AudioSource deathSound;
    void Start()
    {
        deathScreen.SetActive(false);
        player1On = true;
        player2On = false;
        LeftFace.SetActive(false);
        originalPosition = Player1.transform.position;
        pauseScreen.SetActive(false);
        player1.isFrozen = false;
        player2.isFrozen = false;
        Time.timeScale = 1f;
    }

    void Awake()
    {
        player1.OnPlayerDeath += KillPlayer;
        keys.OnPlayerWin += Freeze;
    }

    void Update()
    {
        if (Keyboard.current.tabKey.wasPressedThisFrame && Player2.activeSelf)
        {
            player1On = !player1On;
            player2On = !player2On;
        }

        if (player1On)
        {
            player1.enabled = true;
            player2.enabled = false;
        }
        else if (player2On)
        {
            player1.enabled = false;
            player2.enabled = true;
        }
        else
        {
            player1.enabled = false;
            player2.enabled = false;
        }

        if (Keyboard.current.rKey.wasPressedThisFrame)
        {
            player1.KillPlayer();
        }

        if (Keyboard.current.pKey.wasPressedThisFrame)
        {
            pauseScreen.SetActive(true);
            Time.timeScale = 0f;
        }
    
    }

    void Freeze()
    {
        player1.isFrozen = true;
        player2.isFrozen = true;
    }
    void KillPlayer()
    {
        deathScreen.SetActive(true);
        deathSound.Play();
        StartCoroutine("FreezePlayer");
    }

    IEnumerator FreezePlayer()
    {
        player1.isFrozen = true;
        player2.isFrozen = true;
        yield return new WaitForSecondsRealtime(3f);
        player1.isFrozen = false;
        player2.isFrozen = false;
        RespawnPlayer();
    }
    void RespawnPlayer()
    {  
        deathScreen.SetActive(false);
        Player1.SetActive(true);
        Player1.transform.position = originalPosition;
        player1.dead = false;
        player2.dead = false;
        player1On = true;
        player2On = false;
    }
}
