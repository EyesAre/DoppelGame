using System.Collections;
using UnityEngine;

public class ShooterScript : MonoBehaviour
{

    public GameObject bullet;
    public GameObject FirePoint;
    public GameObject shooter;
    public Vector2 shooterPosition;
    public float shootCooldownTime;
    private bool canShoot = true;
    
    public void Shoot(Vector2 direction)
    {
        shooterPosition = FirePoint.transform.position;
        if (canShoot)
        {
            GameObject newBullet = Instantiate(bullet);
            BulletMovement movement = newBullet.GetComponent<BulletMovement>();
            movement.shooter = this;
            movement.direction = direction.normalized;
            newBullet.transform.position = shooterPosition;
            StartCoroutine(ShootCooldown());
        }
    }

    IEnumerator ShootCooldown()
    {
        canShoot = false;

        yield return new WaitForSecondsRealtime(shootCooldownTime);

        canShoot = true;
    }



    // Update is called once per frame
    void Update()
    {
    }
}
