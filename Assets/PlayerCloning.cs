using UnityEngine;


public class PlayerCloning : MonoBehaviour
{
    public int numberOfClones = 0;
    public GameObject playerClone;


    public void ClonePlayer()
    {
        if (numberOfClones == 0)
        {
            playerClone.SetActive(true);
            playerClone.transform.position = transform.position;
            numberOfClones = 1;
        }
    }

    public void DespawnClone()
    {
        playerClone.SetActive(false);
        playerClone.transform.position = transform.position;
        numberOfClones = 0;
    }
}
