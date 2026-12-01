using UnityEngine;

public class Projectile : MonoBehaviour
{
    [Header("Stats")]
    [SerializeField] private float moveSpeed;
    [SerializeField] private int damage;

    [SerializeField] private ProjectileType type;
    [SerializeField] private GameObject explosion;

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
                DestroyBlock(other);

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
                            DestroyBlock(other);
                        break;

                    case ProjectileType.LightTank:
                        block.lightTankShotsCountForBronzeBlock--;

                        if (block.lightTankShotsCountForBronzeBlock <= 0)
                            DestroyBlock(other);
                        break;

                    case ProjectileType.DestroyerTank:
                        block.destroyerTankShotsCountForBronzeBlock--;

                        if (block.destroyerTankShotsCountForBronzeBlock <= 0)
                            DestroyBlock(other);
                        break;

                    case ProjectileType.Boss:
                        block.bossShotsCountForBronzeBlock--;

                        if (block.bossShotsCountForBronzeBlock <= 0)
                            DestroyBlock(other);
                        break;
                }
            }
        }

        switch (other.tag)
        {
            case "Player":
                if (type != ProjectileType.Player)
                {
                    Destroy(gameObject);

                    PlayerHealth playerHealth = other.GetComponent<PlayerHealth>();

                    playerHealth.TakeDamage(damage);
                }
                break;

            case "Enemy":
                if (type == ProjectileType.Player)
                {
                    Destroy(gameObject);

                    EnemyHealth enemyHealth = other.GetComponent<EnemyHealth>();

                    enemyHealth.TakeDamage(damage);
                }
                break;

            case "Shield":
                if (type != ProjectileType.Player)
                    Destroy(gameObject);
                break;

            case "VIP":
                Destroy(gameObject);

                if (type != ProjectileType.Player)
                {
                    Destroy(other.gameObject);

                    GameSystem.Instance.EndGame(false);
                }
                break;

            case "Bound":
                Destroy(gameObject);
                break;

        }
    }

    private void DestroyBlock(Collider2D col)
    {
        AudioManager.instance.PlaySFX(SfxType.blockExplode);

        Instantiate(explosion, col.transform.position, Quaternion.identity);
        Destroy(col.gameObject);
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
