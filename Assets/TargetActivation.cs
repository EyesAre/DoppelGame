using UnityEngine;

public class TargetActivation : MonoBehaviour
{
    public int targets;
    public MoveOnActivation door;
    [SerializeField] private int number;

    void Update()
    {
        if (targets >= number)
        {
            door.Activate(true);
        }
    }
}
