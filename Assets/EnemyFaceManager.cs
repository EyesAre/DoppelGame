using UnityEngine;

public class EnemyFaceManager : MonoBehaviour
{
    [SerializeField] private GameObject victory;
    [SerializeField] private GameObject death;
    [SerializeField] private GameObject enemy;
    private EnemyHealth health;
    [SerializeField] private PlayerMovement player;

    
    void Start()
    {
        health = enemy.GetComponent<EnemyHealth>();
        victory.SetActive(true);
        death.SetActive(false);
        health.OnEnemyDeath += DeathFace;
        player.OnPlayerDeath += VictoryFace;
    }

    void DeathFace(EnemyStateManager enemy)
    {
        death.SetActive(true);
        victory.SetActive(false);
    }

    void VictoryFace()
    {
        death.SetActive(false);
        victory.SetActive(true);
    }
}
