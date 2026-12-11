using UnityEngine;

public class PortalScript : MonoBehaviour
{
    [SerializeField] private GameObject otherPortal;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            other.transform.position = otherPortal.transform.position;
        }
    }
}
