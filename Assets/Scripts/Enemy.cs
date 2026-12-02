using UnityEngine;
using UnityEngine.Pool;

public class Enemy : MonoBehaviour
{
    public GameObject player;
    public GameObject enemyBody;
    public bool enemyDead = false;
    public float speed = -0.05f;
    public Rigidbody2D rb;
    public BoxCollider2D bc;
    private Vector2 comparePos;
    private bool checkedPOS;
    public bool isPool = false;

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
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.tag == "Wall" || collision.gameObject.tag == "Enemy")
        {
            speed *= -1;
        }
        if(collision.gameObject == player && player.transform.position.y > gameObject.transform.position.y)
        {
            bc.enabled = false;
            enemyDead = true;
            if(isPool == true)
            {
                ReturnToPool();
            }
            else
            {
                Destroy(enemyBody);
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


