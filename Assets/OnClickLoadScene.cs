using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class OnClickLoadScene : MonoBehaviour
{
    public GameObject pauseMenu;
    public void LoadScene(string sceneName)
    {
        StartCoroutine("Load", sceneName);
    }

    IEnumerator Load(string sceneName)
    {
        yield return new WaitForSecondsRealtime(0.25f);
        SceneManager.LoadScene(sceneName);
    }

    public void ResumeGame()
    {
        pauseMenu.SetActive(false);
        Time.timeScale = 1f;
    }
}
