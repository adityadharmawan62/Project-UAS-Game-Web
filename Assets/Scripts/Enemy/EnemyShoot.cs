using UnityEngine;

public class EnemyShoot : MonoBehaviour
{
    [SerializeField] private Transform firePoint;
    [SerializeField] private GameObject projectile;
    
    [SerializeField] private float shootCooldown;

    private float shootTimer;

    void Start()
    {
        shootTimer = shootCooldown;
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
            Instantiate(projectile, firePoint.position, firePoint.rotation);
            shootTimer = shootCooldown; // Reset timer
        }
    }
}