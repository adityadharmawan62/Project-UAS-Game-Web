using UnityEngine;

public class PowerUpEffect : MonoBehaviour
{
    [SerializeField] private PowerUpType type;

    [Header("Only Shield Power Up")]
    [SerializeField] private GameObject shieldPrefab;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerHealth playerHealth = other.GetComponent<PlayerHealth>();
            PlayerShoot playerShoot = other.GetComponent<PlayerShoot>();

            switch (type)
            {
                case PowerUpType.Heart:
                    if (playerHealth != null) playerHealth.AddHealth(1);
                    break;

                case PowerUpType.Shield:
                    // Panggil fungsi di PlayerHealth untuk mengaktifkan shield selama 3 detik
                    if (playerHealth != null) 
                        playerHealth.ActivateShield(3f, shieldPrefab);
                    break;

                case PowerUpType.Auto:
                    // Panggil fungsi di PlayerShoot untuk mengaktifkan auto selama 2.5 detik
                    if (playerShoot != null) 
                        playerShoot.ActivateAutoShoot(2.5f);
                    break;
            }

            // Aman langsung dihancurkan karena Coroutine sekarang berjalan di script Player
            Destroy(gameObject); 
        }
    }
}

public enum PowerUpType
{
    Heart,
    Shield,
    Auto
}