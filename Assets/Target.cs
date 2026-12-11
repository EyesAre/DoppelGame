using UnityEngine;

public class Target : MonoBehaviour
{
    [SerializeField] private TargetActivation target;
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.layer == 10)
        {
            target.targets += 1;
            Destroy(this.gameObject);
        }
    }
}
