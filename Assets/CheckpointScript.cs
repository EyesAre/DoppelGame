using UnityEngine;

public class CheckpointScript : MonoBehaviour
{
    public PlayerManaging manager;
    void Start()
    {
        
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            manager.originalPosition = transform.position;
        }
    }
}
