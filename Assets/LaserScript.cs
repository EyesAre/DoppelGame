

using UnityEngine;

public class LaserScript : MonoBehaviour
{
    public float laserSpeed;
    public float maxX;
    public float minX;
    public GameObject laser;
    public GameObject laserVisual;
    public bool movingLeft;
    public bool inactiveLeft;
    public bool inactiveRight;
    public float inactiveX;
    

    // Update is called once per frame
    void Update()
    {

        if (laser.transform.position.x > maxX)
        {
            movingLeft = true;
        }
        if (laser.transform.position.x < minX )
        {
            movingLeft = false;
        }
        
        if (inactiveLeft)
        {
            if (laser.transform.position.x > inactiveX)
            {
                laserVisual.SetActive(false);
            }
            else
            {
                laserVisual.SetActive(true);
            }
        }
        if (inactiveRight)
        {
            if (laser.transform.position.x < inactiveX)
            {
                laserVisual.SetActive(false);
            }
            else
            {
                laserVisual.SetActive(true);
            }
        }

        if (movingLeft)
        {
            laser.transform.Translate(Vector3.left * laserSpeed * Time.deltaTime);
        }
        else
        {
            laser.transform.Translate(Vector3.right * laserSpeed * Time.deltaTime);
        }
    }
}
