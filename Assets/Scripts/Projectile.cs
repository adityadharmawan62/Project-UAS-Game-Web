using UnityEngine;

public class Projectile : MonoBehaviour
{
    [Header("Stats")]
    [SerializeField] private float moveSpeed;
    [SerializeField] private int damage;

    [SerializeField] private ProjectileType type;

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
        rb.linearVelocity = transform.up * moveSpeed;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.layer == LayerMask.NameToLayer("Block"))
        {
            Destroy(gameObject);

            Block block = other.GetComponent<Block>();

            if (block.blockType == BlockType.Brick)
            {
                Destroy(other.gameObject);

                SpawnPowerUp spawnPowerUp = other.GetComponent<SpawnPowerUp>();

                if (spawnPowerUp != null)
                    spawnPowerUp.InstantiatePowerUp();
            }
            else if (block.blockType == BlockType.Bronze)
            {
                switch (type)
                {
                    case ProjectileType.MediumTank:
                        block.mediumTankShotsCountForBronzeBlock--;

                        if (block.mediumTankShotsCountForBronzeBlock <= 0)
                            Destroy(other.gameObject);
                        break;

                    case ProjectileType.LightTank:
                        block.lightTankShotsCountForBronzeBlock--;

                        if (block.lightTankShotsCountForBronzeBlock <= 0)
                            Destroy(other.gameObject);
                        break;

                    case ProjectileType.DestroyerTank:
                        block.destroyerTankShotsCountForBronzeBlock--;

                        if (block.destroyerTankShotsCountForBronzeBlock <= 0)
                            Destroy(other.gameObject);
                        break;

                    case ProjectileType.Boss:
                        block.bossShotsCountForBronzeBlock--;

                        if (block.bossShotsCountForBronzeBlock <= 0)
                            Destroy(other.gameObject);
                        break;
                }
            }
        }
        else if (other.tag == "Player")
        {
            if (type != ProjectileType.Player)
            {
                Destroy(gameObject);

                PlayerHealth playerHealth = other.GetComponent<PlayerHealth>();

                playerHealth.TakeDamage(damage);
            }
        }
        else if (other.tag == "Enemy")
        {
            if (type == ProjectileType.Player)
            {
                Destroy(gameObject);

                EnemyHealth enemyHealth = other.GetComponent<EnemyHealth>();

                enemyHealth.TakeDamage(damage);
            }
        }
        else if (other.tag == "Shield")
        {
            if (type != ProjectileType.Player)
                Destroy(gameObject);
        }
        else if (other.tag == "VIP")
        {
            Destroy(gameObject);

            if (type != ProjectileType.Player)
            {
                Destroy(other.gameObject);

                GameSystem.Instance.EndGame(false);
            }
        }
    }
}

public enum ProjectileType
{
    Player,
    MediumTank,
    LightTank,
    DestroyerTank,
    Boss
}
