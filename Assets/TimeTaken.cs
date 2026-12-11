using UnityEngine;
using System.Collections;
using TMPro;

public class TimeTaken : MonoBehaviour
{
    private int time = 0;
    [SerializeField] private int increaseTime;
    [SerializeField] private TMP_Text addTime;
    [SerializeField] private TMP_Text timer;
    [SerializeField] private PlayerMovement player;

    public int GetTime()
    {
        return time;
    }
    
    void Start()
    {
        StartCoroutine("Timer");
        addTime.enabled = false;
    }

    void Awake()
    {
        player.OnPlayerDeath += IncreaseTime;
    }

    void IncreaseTime()
    {
        time += increaseTime;
        StartCoroutine("AddingTime");

        UpdateTimerDisplay();
    }

    IEnumerator AddingTime()
    {
        addTime.enabled = true;
        yield return new WaitForSecondsRealtime(1f);
        addTime.enabled = false;
    }

    IEnumerator Timer()
    {
        while (true)
        {
            yield return new WaitForSecondsRealtime(1f);
            time++;

            UpdateTimerDisplay();
        }
    }

    void UpdateTimerDisplay()
    {
        if (timer != null)
        {
            timer.text = "Time to complete: " + time;
        }
    }
}
