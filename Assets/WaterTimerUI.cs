using UnityEngine;
using TMPro;
using System.Threading;

public class WaterTimerUI : MonoBehaviour
{
    public WaterScript water;
    public TMP_Text waterTimer;

    public void Start()
    {
        waterTimer.text = " ";
    }

    void Update()
    {
        if (water.inWater && waterTimer != null)
        {
            waterTimer.text = "Time until drowning: " + water.Countdown;
        }
        else
        {
            waterTimer.text = " ";
        }
    }
}
