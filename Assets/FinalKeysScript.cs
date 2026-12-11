using UnityEngine;
using System;
using UnityEngine.SceneManagement;

public class FinalKeysScript : MonoBehaviour
{
    public GameObject text;

    public int totalKeys;

    public keyUI ui;

    public event Action OnPlayerWin;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (ui.keys != totalKeys)
            {
                text.SetActive(true);
                Invoke("HideText", 10f);
            }
            else
            {
                OnPlayerWin?.Invoke();
            }
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        text.SetActive(false);
    }
    void HideText()
    {
        text.SetActive(false);
    }

    
}
