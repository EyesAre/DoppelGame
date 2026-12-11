using UnityEngine;

public class GenerateItem : MonoBehaviour
{
    private EnemyHealth health;
    public GameObject pickup;
    private Rigidbody2D rb;
    [SerializeField] private float xlaunchspeed;
    [SerializeField] private float ylaunchspeed;
    void Start()
    {
        pickup.SetActive(false);
        rb = pickup.GetComponent<Rigidbody2D>();
    }

    void OnEnable()
    {
        health = GetComponent<EnemyHealth>();
        health.OnEnemyDeath += generatePickup;
    }

    void generatePickup(EnemyStateManager enemy)
    {
        pickup.SetActive(true);
        pickup.transform.position = enemy.transform.position;
        rb.linearVelocityX = xlaunchspeed;
        rb.linearVelocityY = ylaunchspeed;
    }

    void Update()
    {
        
    }
}
