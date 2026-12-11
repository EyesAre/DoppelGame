using UnityEngine;
using System.Collections;

public class SelfReset : MonoBehaviour
{
    private Vector2 originalPosition;
    [SerializeField] private PlayerMovement player;
    void Start()
    {
        originalPosition = transform.position;
    }

    void Awake()
    {
        player.OnPlayerDeath += Reset;
    }

    void Reset()
    {
        StartCoroutine("Resetting");
    }

    IEnumerator Resetting()
    {
        yield return new WaitForSecondsRealtime(3f);
        transform.position = originalPosition;
    }
}
