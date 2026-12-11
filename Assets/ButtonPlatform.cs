
using UnityEngine;

public class ButtonPlatform : MonoBehaviour
{
    public ButtonPress button1;
    public ButtonPress button2;
    
    void Update()
    {
        TwoButtons();
    }
    public void TwoButtons()
    {
        bool bothPressed = button1.isPressed && button2.isPressed;
            
    }
}
