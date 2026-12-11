using UnityEngine;

public class LaserDeactivate : MonoBehaviour, IActivatables
{
    private bool activated;
    public GameObject laser;
    

    public void Activate(bool activated)
    {
        this.activated = activated;
    }

    // Update is called once per frame
    void Update()
    {
        if (activated)
        {
            laser.SetActive(false);
        }
        else
        {
            laser.SetActive(true);
        }
    }
}
