using UnityEngine;
using System.Collections;

public class ConveyorScript : MonoBehaviour
{
    [SerializeField] private PlayerManaging manager;
    [SerializeField] private float conveyorSpeed;
    public GameObject player1;
    public GameObject player2;

    [SerializeField] private float halfLength;
    [SerializeField] private float halfHeight;

    private bool conveyorOn1;
    private bool conveyorOn2;
    [SerializeField] private bool goesUp;

    private Rigidbody2D rb1;
    private Rigidbody2D rb2;
    private float originalGravity;

    void Start()
    {
        rb1 = player1.GetComponent<Rigidbody2D>();
        rb2 = player2.GetComponent<Rigidbody2D>();
        originalGravity = rb1.gravityScale;
    }
    void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject == player1)
        {
            rb1.gravityScale = 0;
            rb1.linearVelocity = new Vector2(rb1.linearVelocity.x, 0);
            manager.player1On = false;
            manager.player2On = false;
            conveyorOn1 = true;
        }
        if (other.gameObject == player2)
        {
            rb2.gravityScale = 0;
            manager.player1On = false;
            manager.player2On = false;
            conveyorOn2 = true;
        }
    }

    void FixedUpdate()
    {
        if (conveyorOn1)
        {
            if (!goesUp)
            {
                player1.transform.Translate(Vector3.right * conveyorSpeed * Time.deltaTime);
            }
            if (goesUp)
            {
                player1.transform.Translate(Vector3.up * conveyorSpeed * Time.deltaTime);
            }
        }

        if (conveyorOn2)
        {
            if (!goesUp)
            {
                player2.transform.Translate(Vector3.right * conveyorSpeed * Time.deltaTime);
            }
           if (goesUp)
            {
                player2.transform.Translate(Vector3.up * conveyorSpeed * Time.deltaTime);
            }
        }
    }

    void Update()
    {
        if (conveyorOn1 || conveyorOn2)
        {
            if (player1.transform.position.x > transform.position.x + halfLength && player1.transform.position.y > transform.position.y + halfHeight)
            {
                StartCoroutine("Movement");
            }
        if (player2.transform.position.x > transform.position.x + halfLength && player2.transform.position.y > transform.position.y + halfHeight)
            {
                StartCoroutine("Movement2");
            }
        }
    }
    IEnumerator Movement()
    {
        rb1.gravityScale = originalGravity;
        yield return new WaitForSecondsRealtime(0.5f);
        manager.player1On = true;
        manager.player2On = false;
        conveyorOn1 = false;
    }

    IEnumerator Movement2()
    {
        rb2.gravityScale = originalGravity;
        yield return new WaitForSecondsRealtime(0.5f);
        manager.player1On = false;
        manager.player2On = true;
        conveyorOn2 = false;
    }
}
