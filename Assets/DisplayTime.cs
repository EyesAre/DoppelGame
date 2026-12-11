using UnityEngine;
using TMPro;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using System.Collections;


public class DisplayTime : MonoBehaviour
{
    [SerializeField] private TMP_Text time;
    [SerializeField] private GameObject winScreen;

    [SerializeField] private TMP_Text timeToComplete;

    [SerializeField] private FinalKeysScript exit;
    [SerializeField] private TMP_Text continueText;

    public float typingSpeed = 0.1f;

    void Start()
    {
        winScreen.SetActive(false);
    }

    [SerializeField] private string message = "Press the ENTER key to continue. ";                               
    private IEnumerator Typing()
    {
        continueText.text = " ";
        string CurrentText = " ";

        yield return new WaitForSeconds(0.5f);

        foreach (char letter in message)
        {
            CurrentText += letter;
            continueText.text = CurrentText + "|";
            yield return new WaitForSeconds(typingSpeed);
        }
        for (int i=0; i<=2; i++)
        {
            continueText.text = CurrentText;
            yield return new WaitForSeconds(0.5F);
            continueText.text = CurrentText.Substring(0, CurrentText.Length - 1)+ "|";
            yield return new WaitForSeconds(0.5F);
        }
        continueText.text = CurrentText;
    }

    void Awake()
    {
        exit.OnPlayerWin += TimeDisplay;
    }

    void TimeDisplay()
    {
        time.text = "Time: " + timeToComplete.text.Substring(17);
        winScreen.SetActive(true);
        StartCoroutine("Typing");
    }

    void Update()
    {
        if (Keyboard.current.enterKey.wasPressedThisFrame)
        {
            Invoke("NextScene", 0.5f);
        }
    }

    void NextScene()
    {
        LevelManager.UnlockNextLevel(SceneManager.GetActiveScene().buildIndex);
        Debug.Log("Loading next scene");
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }
}
