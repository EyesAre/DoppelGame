using UnityEngine;
using System.Collections;

public enum EnemyType 
{
    movingEnemy,
    gunEnemy
}

public class EnemyStateManager : MonoBehaviour
{
    public float xoffset;
    public float yoffset;
    public float EnemySpeed;
    public PlayerMovement player;
    public PlayerMovement player1;
    public GameObject Player;
    public GameObject Player1;
    public Vector2 originalPosition;
    public ShooterScript shooter;
    public EnemyType type;
    [SerializeField] private EnemyHealth health;
    public float rotationSpeed;

    public float initialAngle;

    EnemyBaseState currentState;
    public EnemyPatrolState PatrolState = new EnemyPatrolState();
    public EnemyChaseState ChaseState = new EnemyChaseState();
    public EnemyVictoryState VictoryState = new EnemyVictoryState();
    public EnemyConfusionState ConfusionState = new EnemyConfusionState();
    public EnemyDeathState DeathState = new EnemyDeathState();


    void Start()
    {
        currentState = PatrolState;
        currentState.EnterState(this);
        originalPosition = this.transform.position;
    }
    void Awake()
    {
        health = GetComponent<EnemyHealth>();
    }

    private void OnEnable()
    {
        if (health != null)
        {
            health.OnEnemyDeath += Death;
        }
        player.OnPlayerDeath += Reset;
    }

    void Update()
    {
        currentState.UpdateState(this);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        currentState.OnCollisionEnter2D(this, collision);
    }

    private void Reset()
    {
        StartCoroutine("Resetting");
    }

    IEnumerator Resetting()
    {
        yield return new WaitForSecondsRealtime(3f);
        transform.position = originalPosition;
        SwitchState(PatrolState);
    }

    public void SwitchState(EnemyBaseState state)
    {
        currentState = state;
        state.EnterState(this);
    }
    public void Death(EnemyStateManager enemy)
    {
        enemy.SwitchState(enemy.DeathState);
    }
    public float GetShortestDistanceToPlayer(EnemyStateManager enemy)
    {
        GameObject[] players = GameObject.FindGameObjectsWithTag("Player");

        float minDistance = float.PositiveInfinity;
        Vector2 currentPosition = enemy.transform.position;

        foreach (GameObject player in players)
        {
            float distance = Vector2.Distance(currentPosition, player.transform.position);

            if (distance < minDistance)
            {
                minDistance = distance;
            }
        }

        return minDistance;
    }
}

public abstract class EnemyBaseState
{
    public abstract void EnterState(EnemyStateManager enemy);
    public abstract void UpdateState(EnemyStateManager enemy);
    public abstract void OnCollisionEnter2D(EnemyStateManager enemy, Collision2D collision);

}

public class EnemyConfusionState : EnemyBaseState
{
    private Vector2 originalPosition;
    private float EnemySpeed;
    public override void EnterState(EnemyStateManager enemy)
    {
        originalPosition = enemy.originalPosition;
        EnemySpeed = enemy.EnemySpeed;
    }

    public override void UpdateState (EnemyStateManager enemy)
    {
        if (enemy.type == EnemyType.movingEnemy)
        {
            enemy.transform.position = Vector2.MoveTowards(
                enemy.transform.position,
                originalPosition,
                EnemySpeed * Time.deltaTime
            );
            if ((Vector2) enemy.transform.position == (Vector2) originalPosition)
            {
                enemy.SwitchState(enemy.PatrolState);
            }
            if (enemy.GetShortestDistanceToPlayer(enemy) < 8)
            {
                enemy.SwitchState(enemy.ChaseState);
            }
        }
        if (enemy.type == EnemyType.gunEnemy)
        {
            if (enemy.GetShortestDistanceToPlayer(enemy) < 11)
            {
                enemy.SwitchState(enemy.ChaseState);
            }
        }
    }

    public override void OnCollisionEnter2D(EnemyStateManager enemy, Collision2D collision)
    {
        
    }
}

public class EnemyChaseState : EnemyBaseState
{
    private Vector2 CurrentPosition;
    public PlayerMovement player;
    public PlayerMovement player1;
    public GameObject Player;
    public GameObject Player1;
    public GameObject target;
    public ShooterScript shooter;
    private float angle;
    
    private float EnemySpeed;
    public override void EnterState(EnemyStateManager enemy)
    {
        int defaultLayer = LayerMask.NameToLayer("Default");
        int groundLayer = LayerMask.NameToLayer("Ground");
        int objectLayer = enemy.gameObject.layer;
        EnemySpeed = enemy.EnemySpeed;

        player = enemy.player;
        player1 = enemy.player1;
        Player = enemy.Player;
        Player1 = enemy.Player1;
        shooter = enemy.shooter;
        if (enemy.type == EnemyType.movingEnemy)
        {
            Physics2D.IgnoreLayerCollision(objectLayer, groundLayer, true);
            Physics2D.IgnoreLayerCollision(objectLayer, defaultLayer, true);
            angle = enemy.initialAngle;
        }
     }

    public override void UpdateState(EnemyStateManager enemy)
    {
        CurrentPosition = enemy.transform.position;
        float DistanceToPlayer = Vector2.Distance(CurrentPosition, player.transform.position);
        float DistanceToPlayerClone;
        if (player1 != null)
        {
            DistanceToPlayerClone = Vector2.Distance(CurrentPosition, player1.transform.position);
            if (DistanceToPlayerClone < DistanceToPlayer)
            {
                target = Player1;
            }
            else
            {
                target = Player;
            }
        }
        else
        {
            target = Player;
        }

        if (enemy.type == EnemyType.movingEnemy)
        {
            enemy.transform.position = Vector2.MoveTowards(
                enemy.transform.position,
                target.transform.position,
                EnemySpeed * Time.deltaTime
            );

            Vector2 AngleToTarget = (Vector2) target.transform.position - CurrentPosition;

            shooter.Shoot(AngleToTarget);

            if (enemy.GetShortestDistanceToPlayer(enemy) > 12)
            {
                enemy.SwitchState(enemy.ConfusionState);
            }
        }

        if (enemy.type == EnemyType.gunEnemy)
        {
            Vector2 direction = (Vector2) target.transform.position - CurrentPosition;
            angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg - enemy.initialAngle;
            float angleThisFrame = enemy.rotationSpeed * Time.deltaTime;
            float currentZangle = enemy.transform.localEulerAngles.z;
            float newZangle = Mathf.MoveTowardsAngle(currentZangle, angle, angleThisFrame);
            enemy.transform.localRotation = Quaternion.Euler(0, 0, newZangle);
            shooter.Shoot(direction);
            if (enemy.GetShortestDistanceToPlayer(enemy) > 28)
            {
                enemy.SwitchState(enemy.ConfusionState);
            }
        }
    }

    public override void OnCollisionEnter2D(EnemyStateManager enemy, Collision2D collision)
    {
        if (collision.gameObject == target)
        {
            player.KillPlayer();
            enemy.SwitchState(enemy.VictoryState);
        }
        
    }
}

public class EnemyDeathState : EnemyBaseState
{
    private Rigidbody2D rb;

    public override void EnterState(EnemyStateManager enemy)
    {
        rb = enemy.GetComponent<Rigidbody2D>();
        rb.simulated = true;
        rb.linearVelocityX = 0;
        rb.linearVelocityY = 0;
        rb.gravityScale = 1.5F;

        int defaultLayer = LayerMask.NameToLayer("Default");
        int groundLayer = LayerMask.NameToLayer("Ground");
        int objectLayer = enemy.gameObject.layer;
        Physics2D.IgnoreLayerCollision(objectLayer, groundLayer, false);
        Physics2D.IgnoreLayerCollision(objectLayer, defaultLayer, false);
    }
    public override void UpdateState(EnemyStateManager enemy)
    {
        
    }
    public override void OnCollisionEnter2D(EnemyStateManager enemy, Collision2D collision)
    {
        
    }
}

public class EnemyPatrolState : EnemyBaseState
{
    public EnemyStateManager enemy;
    public float xoffset;
    public float yoffset;
    public float EnemySpeed;
    private Vector3 originalPosition;
    private Vector3 finalPosition;
    private Vector3 targetPosition;
    private float rotationSpeed;
    private float currentZangle;
    private Rigidbody2D rb;


    public override void EnterState(EnemyStateManager enemy)
    {
        xoffset = enemy.xoffset;
        yoffset = enemy.yoffset;
        EnemySpeed = enemy.EnemySpeed;
        rotationSpeed = enemy.rotationSpeed;
        currentZangle = 0;

        rb = enemy.GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;

        originalPosition = new Vector3 (enemy.transform.position.x, enemy.transform.position.y, enemy.transform.position.z);
        finalPosition = new Vector3 (enemy.transform.position.x + xoffset, enemy.transform.position.y + yoffset, enemy.transform.position.z);
        targetPosition = finalPosition;
    }

    public override void UpdateState(EnemyStateManager enemy)
    {
        if (enemy.type == EnemyType.movingEnemy)
        {
            enemy.transform.position = Vector3.MoveTowards(
            enemy.transform.position,
            targetPosition,
            EnemySpeed * Time.deltaTime
            );
        
            if (enemy.transform.position.x >= finalPosition.x && enemy.transform.position.y >= finalPosition.y)
            {
                targetPosition = originalPosition;
            }
            else if (enemy.transform.position.x <= originalPosition.x && enemy.transform.position.y <= originalPosition.y)
            {
                targetPosition = finalPosition;
            }

            if (enemy.GetShortestDistanceToPlayer(enemy) < 8)
            {
                enemy.SwitchState(enemy.ChaseState);
            }
        }

        if (enemy.type == EnemyType.gunEnemy)
        {
            float angleThisFrame = rotationSpeed * Time.deltaTime;
            enemy.transform.localRotation *= Quaternion.Euler(0, 0, angleThisFrame);
            currentZangle += angleThisFrame;
            if (currentZangle > 50 || currentZangle < -50)
            {
                rotationSpeed = -1 * rotationSpeed;
            }
            if (enemy.GetShortestDistanceToPlayer(enemy) < 17)
            {
                enemy.SwitchState(enemy.ChaseState);
            }
        }
    }


    public override void OnCollisionEnter2D(EnemyStateManager enemy, Collision2D collision)
    {
        
    }
}

public class EnemyVictoryState : EnemyBaseState
{
    private Vector2 originalPosition;
    private float EnemySpeed;
    public override void EnterState(EnemyStateManager enemy)
    {
        originalPosition = enemy.originalPosition;
        EnemySpeed = enemy.EnemySpeed;
        enemy.SwitchState(enemy.PatrolState);
    }

    public override void UpdateState(EnemyStateManager enemy)
    {
        
    }

    public override void OnCollisionEnter2D(EnemyStateManager enemy, Collision2D collision)
    {
        
    }
}