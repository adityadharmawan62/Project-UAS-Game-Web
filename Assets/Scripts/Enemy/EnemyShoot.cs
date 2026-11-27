using UnityEngine;

public class EnemyShoot : MonoBehaviour
{
    [Header("Shoot System")]
    [SerializeField] private Transform firePoint;
    [SerializeField] private GameObject projectile;

    private float shootTimer;
    private EnemyData enemyData;

    void Awake()
    {
        enemyData = GetComponent<EnemyData>();
    }

    void Start()
    {
        shootTimer = enemyData.data.shootCooldown;
    }

    void Update()
    {
        // Selalu menghitung mundur timer cooldown peluru
        if (shootTimer > 0f)
        {
            shootTimer -= Time.deltaTime;
        }
    }

    // Dipanggil oleh EnemyMovement ketika dekat target atau saat random behaviour
    public void Shoot()
    {
        if (shootTimer <= 0f)
        {
            CheckEnemyType();
            Instantiate(projectile, firePoint.position, firePoint.rotation);
            shootTimer = enemyData.data.shootCooldown; // Reset timer
        }
    }

    private void CheckEnemyType()
    {
        if (enemyData.data.enemyName != "Boss")
            AudioManager.instance.PlaySFX(SfxType.tankShooting);
        else
            AudioManager.instance.PlaySFX(SfxType.bossShoot);
    }
}