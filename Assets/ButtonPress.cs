using UnityEngine;

public class ButtonPress : MonoBehaviour
{
    public bool isPressed;
    public Transform buttonCheck;
    public float CheckButtonRadius = 0.1f;
    public LayerMask playerLayer;
    public MonoBehaviour targetComponent;
    private IActivatables target;

    void Awake()
    {
        target = targetComponent as IActivatables;
    }
    
    public void CheckButton()
    {
        isPressed = Physics2D.OverlapCircle(
            buttonCheck.position,
            CheckButtonRadius,
            playerLayer
        );
    }

    void Update()
    {
        CheckButton();

        if (target != null)
        {
            target.Activate(isPressed);
        }
    }   
}
