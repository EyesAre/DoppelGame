using UnityEngine;
using System.Collections;

public class LevelComplete : MonoBehaviour
{
    [SerializeField] private int twoStarTime;
    [SerializeField] private int threeStarTime;

    [SerializeField] private TimeTaken time;
    [SerializeField] private FinalKeysScript endingScript;


    [SerializeField] private GameObject star1;
    [SerializeField] private GameObject star2;
    [SerializeField] private GameObject star3;

    
    
    void Awake()
    {
        star1.SetActive(false);
        star2.SetActive(false);
        star3.SetActive(false);
        endingScript.OnPlayerWin += CheckStars;
    }

    void CheckStars()
    {
        int timeToComplete = time.GetTime();
        if (timeToComplete > twoStarTime)
        {
            StartCoroutine("OneStar");
        }
        else if (timeToComplete <= threeStarTime)
        {
            StartCoroutine("ThreeStar");
        }
        else
        {
            StartCoroutine("TwoStar");
        }
    }

    IEnumerator OneStar()
    {
        yield return new WaitForSecondsRealtime(0.5f);
        star1.SetActive(true);
    }

    IEnumerator TwoStar()
    {
        yield return new WaitForSecondsRealtime(0.5f);
        star1.SetActive(true);
        yield return new WaitForSecondsRealtime(1f);
        star2.SetActive(true);
    }

    IEnumerator ThreeStar()
    {
        yield return new WaitForSecondsRealtime(0.5f);
        star1.SetActive(true);
        yield return new WaitForSecondsRealtime(1f);
        star2.SetActive(true);
        yield return new WaitForSecondsRealtime(1f);
        star3.SetActive(true);
    }
}
