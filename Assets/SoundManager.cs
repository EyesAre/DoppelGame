using UnityEngine;

public class SoundManager : MonoBehaviour
{

    [SerializeField] private AudioSource audioSource;

    public void PlaySound()
    {
        audioSource.Play();
    }
}
