using UnityEngine;

public class Projectile : MonoBehaviour
{
    // [Header("Only Enemy Projectile")]
    // public EnemyData enemyData;

    [Header("Stats")]
    [SerializeField] private float moveSpeed;
    [SerializeField] private int damage;

    private Rigidbody2D rb;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        Destroy(gameObject, 3f);

    }

    private void FixedUpdate()
    {
        rb.linearVelocity = transform.right * moveSpeed;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        Destroy(gameObject);

        if (other.gameObject.layer == LayerMask.NameToLayer("Block"))
        {
            Block block = other.GetComponent<Block>();

            if (block.blockType == BlockType.Brick)
            {
                Destroy(other.gameObject);
            }
            else if (block.blockType == BlockType.Bronze)
            {
                Destroy(other.gameObject);
            }
        }
        else if (other.tag == "Player")
        {
            PlayerHealth playerHealth = other.GetComponent<PlayerHealth>();

            playerHealth.TakeDamage(damage);
        }
        else if (other.tag == "Enemy")
        {
            EnemyHealth enemyHealth = other.GetComponent<EnemyHealth>();

            enemyHealth.TakeDamage(damage);
        }
    }
}

