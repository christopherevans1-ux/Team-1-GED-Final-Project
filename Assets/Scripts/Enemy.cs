using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Pool;

public class Enemy : MonoBehaviour
{

    public enum State { Patrol, Chase}
    private State currentState = State.Patrol;


    public GameObject player;
    public GameObject enemyBody;
    public bool enemyDead = false;
    public float speed = -0.05f;
    public Rigidbody2D rb;
    public BoxCollider2D bc;
    private Vector2 comparePos;
    private bool checkedPOS;
    public bool isPool = false;

    private float patrolSpeed = 2f;
    private float chaseSpeed = 4f;
    private float detectionRange = 5f;
    private float loseSightRange = 7f;

   [SerializeField] private Transform[] waypoints;
    private int currentWaypointIndex = 0;


    public IObjectPool<Enemy> Pool { get; set; }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    
    protected virtual void Awake()
    {
        
    }
    
    protected virtual void Start()
    {
        player = GameObject.Find("Player");
        bc.GetComponent<BoxCollider2D>();
        rb.GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    protected virtual void Update()
    {
        comparePos = gameObject.transform.position - player.transform.position;
        if (comparePos.x <= 25 && comparePos.y <= 25 && comparePos.x > 0 && comparePos.y > 0 || comparePos.x >= -25 && comparePos.y >= -25 && comparePos.x < 0 && comparePos.y < 0) checkedPOS = true;
        if (enemyDead == false && checkedPOS == true)
        {
            gameObject.transform.position += new Vector3(speed, 0, 0);
            if (rb.linearVelocity.magnitude > speed)
            {
                rb.linearVelocity = rb.linearVelocity.normalized * speed;
            }
        }

        float distanceoPlayer = Vector2.Distance(transform.position, player.transform.position);

        switch (currentState)
        {
            case State.Patrol:
                Patrol();
                if (distanceoPlayer <= detectionRange)
                {
                    currentState = State.Chase;
                }
                break;

            case State.Chase:
                Chase();
                if (distanceoPlayer > loseSightRange)
                {
                    currentState = State.Patrol;
                }
                break;
        }
    }

    private void Patrol()
    {
        if (waypoints.Length == 0) return;

        Transform targetWaypoint = waypoints[currentWaypointIndex]; 
        MoveTowards(targetWaypoint.position, patrolSpeed);

        if (Vector2.Distance(transform.position, targetWaypoint.position) < 0.2f)
        {
            currentWaypointIndex = (currentWaypointIndex + 1) % waypoints.Length;
        }
    }

    private void Chase()
    {
        MoveTowards(player.transform.position, chaseSpeed);
    }

    private void MoveTowards(Vector2 targetPosition, float moveSpeed)
    {
        Vector2 direction = (targetPosition - (Vector2)transform.position).normalized;
        rb.linearVelocity = direction * moveSpeed;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.tag == "Wall" || collision.gameObject.tag == "Enemy")
        {
            speed *= -1;
        }
        if(collision.gameObject == player && player.transform.position.y > gameObject.transform.position.y)
        {
            Vector2 impactPosition = collision.GetContact(0).point;
            if(player.GetComponent<Subject>() != null)
            {
                player.GetComponent<Subject>().NotifyStomp(impactPosition);
            }
            player.GetComponent<Movement>().EnableLandingVFX();
            bc.enabled = false;
            enemyDead = true;
            if(isPool == true)
            {
                ReturnToPool();
            }
            else
            {
                enemyBody.SetActive(false);
            }
            player.GetComponent<Movement>().rb.AddForce(player.GetComponent<Movement>().jumpForce, (ForceMode2D)ForceMode.Impulse);
            player.GetComponent<Movement>().jumpedEnemy = true;
        }
    }

    private void ReturnToPool()
    {
        Pool.Release(this);
    }

}


