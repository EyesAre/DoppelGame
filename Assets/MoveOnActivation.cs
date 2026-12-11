using UnityEngine;


public class MoveOnActivation : MonoBehaviour, IActivatables
{
    public float OpenHeight;
    public float OpenLength;
    public float OpenSpeed;
    public GameObject movingObject;
    private Vector3 originalPosition;
    private Vector3 finalPosition;
    private bool activated;
    void Start()
    {
        originalPosition = new Vector3(
            movingObject.transform.position.x, 
            movingObject.transform.position.y,
            movingObject.transform.position.z);
        
        finalPosition = new Vector3(
            movingObject.transform.position.x + OpenLength,
            movingObject.transform.position.y + OpenHeight,
            movingObject.transform.position.z
        );
    }

    void Update()
    {
        if (movingObject == null)
        {
            return;
        }
        else if (activated)
        {
            movingObject.transform.position = Vector3.MoveTowards(
            movingObject.transform.position,
            finalPosition,
            OpenSpeed * Time.deltaTime
            );
        }
        else
        {
            movingObject.transform.position = Vector3.MoveTowards(
            movingObject.transform.position,
            originalPosition,
            OpenSpeed * Time.deltaTime
            );
        }
    }

    public void Activate(bool activated)
    {
        this.activated = activated;
    }
}
