using UnityEngine;

public class LavaDeath : MonoBehaviour
{
    public PlayerMovement KillPlayer;
    void Start()
    {
    }

    void OnTriggerEnter2D (Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            KillPlayer.KillPlayer();
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
