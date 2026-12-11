using UnityEngine;

public class RotateGun : MonoBehaviour
{
    [SerializeField] private PlayerMovement player;
    [SerializeField] private float rotationSpeed;
    [SerializeField] private float maxRotation;
    public float currentZangle;

    void Start()
    {
        currentZangle = 0;
    }

    void OnEnable()
    {
        player.OnQPressed += RotateLeft;
        player.OnEPressed += RotateRight;
    }

    void OnDisable()
    {
        player.OnQPressed -= RotateLeft;
        player.OnEPressed -= RotateRight;
    }

    void Update()
    {
        currentZangle = (currentZangle + 180) % 360 - 180;
    }

    void RotateLeft()
    {
        float angleThisFrame = rotationSpeed * Time.deltaTime;
        if (currentZangle < maxRotation)
        {
            currentZangle += angleThisFrame;
            transform.localRotation *= Quaternion.Euler(0, 0, angleThisFrame);
        }
    }

    void RotateRight()
    {
        float angleThisFrame = -1 * rotationSpeed * Time.deltaTime;
        if (currentZangle > -1 * maxRotation)
        {
            currentZangle += angleThisFrame;
            transform.localRotation *= Quaternion.Euler(0, 0, angleThisFrame);
        }
    }
}
