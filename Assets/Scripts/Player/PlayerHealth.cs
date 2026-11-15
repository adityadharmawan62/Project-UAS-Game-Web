using UnityEngine;
using System.Collections.Generic;
using System.Collections;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField] private Transform healthContent;
    [SerializeField] private GameObject healthPrefab;

    public int maxHealth;
    [HideInInspector] public int currentHealth;

    // Menyimpan daftar UI health yang aktif
    private List<GameObject> activeHealthIcons = new List<GameObject>();

    // Tambahkan variabel ini di bagian atas class
    private Coroutine shieldCoroutine;
    private GameObject activeShieldInstance;

    private void Awake()
    {
        currentHealth = maxHealth;
    }

    void Start()
    {
        InitializeHealthUI();
    }

    // Fungsi untuk men-spawn healthPrefab sesuai healthCount
    private void InitializeHealthUI()
    {
        for (int i = 0; i < currentHealth; i++)
        {
            GameObject newHealthIcon = Instantiate(healthPrefab, healthContent);
            activeHealthIcons.Add(newHealthIcon);
        }
    }

    // Fungsi publik yang bisa dipanggil oleh script lain (misalnya script Musuh/Peluru)
    public void TakeDamage(int damage)
    {
        for (int i = 0; i < damage; i++)
        {
            // Pastikan health masih ada sebelum dikurangi
            if (currentHealth > 0)
            {
                currentHealth--;

                // Ambil icon health terakhir dari list
                int lastIndex = activeHealthIcons.Count - 1;
                GameObject iconToRemove = activeHealthIcons[lastIndex];

                // Hapus dari list dan hancurkan object-nya
                activeHealthIcons.RemoveAt(lastIndex);
                Destroy(iconToRemove);

                // Cek apakah pemain mati
                if (currentHealth <= 0)
                {
                    Die();
                    break;
                }
            }
        }
    }

    // Untuk menambah darah saat mendapat powerup
    public void AddHealth(int healAmount)
    {
        for (int i = 0; i < healAmount; i++)
        {
            // Pastikan darah tidak melebihi batas maxHealth
            if (currentHealth < maxHealth)
            {
                currentHealth++;

                // Spawn UI Icon Health baru dan masukkan ke dalam list
                GameObject newHealthIcon = Instantiate(healthPrefab, healthContent);
                activeHealthIcons.Add(newHealthIcon);
            }
            else
            {
                // Jika darah sudah penuh, hentikan perulangan
                break;
            }
        }
    }

    private void Die()
    {
        Destroy(gameObject);
        Debug.Log("Player mati! Tambahkan logika Game Over di sini.");
        
        // Panggil event mati atau Game Manager di sini
        GameSystem.Instance.EndGame(false);
    }

    // Tambahkan fungsi ini
    public void ActivateShield(float duration, GameObject shieldPrefab)
    {
        // Jika shield sudah aktif, reset timernya agar tidak tumpang tindih
        if (shieldCoroutine != null)
        {
            StopCoroutine(shieldCoroutine);
        }
        else
        {
            // Jika belum ada shield, buat shield baru dan matikan collider
            activeShieldInstance = Instantiate(shieldPrefab, transform);
            activeShieldInstance.transform.localPosition = Vector2.zero;

            BoxCollider2D playerCol = GetComponent<BoxCollider2D>();
            if (playerCol != null) playerCol.enabled = false;
        }

        // Mulai timer baru
        shieldCoroutine = StartCoroutine(ShieldSequence(duration));
    }

    private IEnumerator ShieldSequence(float duration)
    {
        yield return new WaitForSeconds(duration);

        // Setelah durasi habis, hancurkan shield dan nyalakan collider
        if (activeShieldInstance != null)
        {
            Destroy(activeShieldInstance);
        }

        BoxCollider2D playerCol = GetComponent<BoxCollider2D>();
        if (playerCol != null) playerCol.enabled = true;

        shieldCoroutine = null;
    }
}