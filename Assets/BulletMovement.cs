using UnityEngine;

public class BulletMovement : MonoBehaviour
{
    public float bulletSpeed;
    public ShooterScript shooter;
    public Vector2 direction;
    private bool hasCollided;
    void Start()
    {
        hasCollided = false;
    }

    void Update()
    {
        transform.position += (Vector3) direction * bulletSpeed * Time.deltaTime;
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject != shooter.gameObject)
        {
            if (!hasCollided)
            {
                IDamageables target = collision.gameObject.GetComponent<IDamageables>();
                if (target != null)
                {
                    target.TakeDamage(25);
                }
                hasCollided = true;
            }
            Destroy(this.gameObject);
        }
    }
}
