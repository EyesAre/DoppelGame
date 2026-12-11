using UnityEngine;

public class TextTrigger : MonoBehaviour
{
    public GameObject text;

    void Start()
    {
        
    }
    
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            text.SetActive(true);
            Invoke("HideText", 10f);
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




    // Update is called once per frame
    void Update()
    {
        
    }
}
