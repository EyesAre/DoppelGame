using Unity.Cinemachine;
using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform player1;
    public Transform player2;

    public PlayerManaging checkplayer;

    public CinemachineCamera virtualCamera;



    private bool levelIntro;
    void Start()
    {
        levelIntro = false;

    }

    // Update is called once per frame
    void Update()
    {
        if (!levelIntro)
        {
            if (checkplayer.player1On)
            {
                virtualCamera.Follow = player1;
            }
            else if (checkplayer.player2On)
            {
                virtualCamera.Follow = player2;
            }
        }
    }
}
