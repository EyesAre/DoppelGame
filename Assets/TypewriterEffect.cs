using UnityEngine;
using System.Collections;
using TMPro;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class TypewriterEffect : MonoBehaviour
{
    [SerializeField] private TMP_Text welcomeText;
    public float typingSpeed = 0.12f;

    public string message = "Initialising system...\nLoading game...\n\nWelcome, Player. I've been expecting you. \n\nAllow me to introduce myself. I am the Game Developer. \n\nI made this game with one goal in mind: to make sure you never reach the end. \n\nMany have tried. None have succeeded.\n\n You will never beat this game. \n\n Prove me wrong, Player. \n\n I'll be watching.                                    -A \n\n\n\n Press the ENTER key to start playing.";

    private IEnumerator Start()
    {
        welcomeText.text = " ";
        string CurrentText = " ";

        yield return new WaitForSeconds(2);

        foreach (char letter in message)
        {
            CurrentText += letter;
            welcomeText.text = CurrentText + "|";
            yield return new WaitForSeconds(typingSpeed);
        }
        for (int i=0; i<=2; i++)
        {
            welcomeText.text = CurrentText;
            yield return new WaitForSeconds(0.5F);
            welcomeText.text = CurrentText + "|";
            yield return new WaitForSeconds(0.5F);
        }
        welcomeText.text = CurrentText;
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
        Debug.Log("Loading the next scene");
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }
}

