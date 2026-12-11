using System.Collections;
using UnityEngine;

public class StationaryLaserScript : MonoBehaviour
{
    [SerializeField] private GameObject laserVisual;
    [SerializeField] private float timeOn;
    [SerializeField] private float timeOff;
    [SerializeField] private float flickerTime;
    [SerializeField] private float timeOffset;

    void Start()
    {
        laserVisual.SetActive(true);
        StartCoroutine("Alternating");
    }

    IEnumerator Alternating()
    {
        yield return new WaitForSecondsRealtime(timeOffset);
        while(true)
        {
            yield return new WaitForSecondsRealtime(timeOn);
            laserVisual.SetActive(false);

            for (int i=1; i<=5; i++)
            {
                yield return new WaitForSecondsRealtime(flickerTime);
                laserVisual.SetActive(true);
                yield return new WaitForSecondsRealtime(flickerTime);
                laserVisual.SetActive(false);
            }

            yield return new WaitForSecondsRealtime(timeOff);
            laserVisual.SetActive(true);

            for (int i=1; i<=5; i++)
            {
                yield return new WaitForSecondsRealtime(flickerTime);
                laserVisual.SetActive(false);
                yield return new WaitForSecondsRealtime(flickerTime);
                laserVisual.SetActive(true);
            }
        }
    }
}
