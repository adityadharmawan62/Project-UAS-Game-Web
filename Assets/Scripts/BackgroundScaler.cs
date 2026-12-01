using UnityEngine;

public class BackgroundScaler : MonoBehaviour
{
    void Start()
    {
        AdjustBackground();
    }

    public void AdjustBackground()
    {
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr == null || sr.sprite == null) return;

        // Reset skala ke 1 terlebih dahulu untuk perhitungan akurat
        transform.localScale = Vector3.one;

        // Ambil ukuran asli sprite dalam satuan Unity unit
        float width = sr.sprite.bounds.size.x;
        float height = sr.sprite.bounds.size.y;

        // Hitung tinggi & lebar pandangan kamera Orthographic saat ini
        float worldScreenHeight = Camera.main.orthographicSize * 2.0f;
        float worldScreenWidth = worldScreenHeight / Screen.height * Screen.width;

        // Hitung rasio skala yang dibutuhkan untuk lebar dan tinggi
        float scaleX = worldScreenWidth / width;
        float scaleY = worldScreenHeight / height;

        // Pilih skala terbesar agar seluruh layar tertutup tanpa celah (Aspect Fill)
        float finalScale = Mathf.Max(scaleX, scaleY);

        transform.localScale = new Vector3(finalScale, finalScale, 1f);
    }
}