using UnityEngine;
using System.Collections.Generic;

public class EnemyHealth : MonoBehaviour
{
    [SerializeField] private GameObject explosion;

    private int healthCount;
    private EnemyData enemyData;
    private SpawnPowerUp spawnPowerUp;

    private void Awake()
    {
        enemyData = GetComponent<EnemyData>();
        spawnPowerUp = GetComponent<SpawnPowerUp>();
    }

    private void Start()
    {
        healthCount = enemyData.data.health;
    }

    // Fungsi publik yang bisa dipanggil oleh script lain (misalnya script Musuh/Peluru)
    public void TakeDamage(int damage)
    {
        // Pastikan health masih ada sebelum dikurangi
        if (healthCount > 0)
        {
            healthCount--;

            // Cek apakah pemain mati
            if (healthCount <= 0)
            {
                Die();
            }
        }
    }

    private void Die()
    {
        AudioManager.instance.StopSFX(SfxType.bossMove);
        AudioManager.instance.PlaySFX(SfxType.tankExplode);

        Instantiate(explosion, transform.position, Quaternion.identity);
        Destroy(gameObject);

        GameSystem.Instance.UpdateScore(enemyData.data.getScored);

        if (spawnPowerUp != null)
            spawnPowerUp.InstantiatePowerUp();
    }
}