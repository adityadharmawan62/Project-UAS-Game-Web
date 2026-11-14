using UnityEngine;
using System.Collections.Generic;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField] private Transform healthContent;
    [SerializeField] private GameObject healthPrefab;
    [SerializeField] private int healthCount;

    // Menyimpan daftar UI health yang aktif
    private List<GameObject> activeHealthIcons = new List<GameObject>();

    void Start()
    {
        InitializeHealthUI();
    }

    // Fungsi untuk men-spawn healthPrefab sesuai healthCount
    private void InitializeHealthUI()
    {
        for (int i = 0; i < healthCount; i++)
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
            if (healthCount > 0)
            {
                healthCount--;

                // Ambil icon health terakhir dari list
                int lastIndex = activeHealthIcons.Count - 1;
                GameObject iconToRemove = activeHealthIcons[lastIndex];
                
                // Hapus dari list dan hancurkan object-nya
                activeHealthIcons.RemoveAt(lastIndex);
                Destroy(iconToRemove);

                // Cek apakah pemain mati
                if (healthCount <= 0)
                {
                    Die();
                    break; 
                }
            }
        }
    }

    private void Die()
    {
        Destroy(gameObject);
        Debug.Log("Player mati! Tambahkan logika Game Over di sini.");
        // Panggil event mati atau Game Manager di sini
    }
}