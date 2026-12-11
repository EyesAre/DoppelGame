using UnityEngine;
using UnityEngine.UI;

public class TwoButtonController : MonoBehaviour
{
    public ButtonPress button1;
    public ButtonPress button2;
    public MonoBehaviour targetComponent;
    private IActivatables target;

    void Awake()
    {
        target = targetComponent as IActivatables;
    }
    

    void Update()
    {
        button1.CheckButton();
        button2.CheckButton();

        if (target != null)
        {
            target.Activate(button1.isPressed && button2.isPressed);
        }
    }   
}
