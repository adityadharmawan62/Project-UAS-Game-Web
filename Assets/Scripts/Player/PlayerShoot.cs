using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class PlayerShoot : MonoBehaviour
{
    [SerializeField] private Transform firePoint;
    [SerializeField] private GameObject projectile;

    [SerializeField] private float shootCooldown;
    [SerializeField] private float autoShootCooldown;

    private float defaultShootCooldown; // Tambahkan variabel untuk menyimpan cooldown asli
    private float shootTimer;
    private bool isUseAutoPowerUp = false;
    private Coroutine autoShootCoroutine;

    void Start()
    {
        defaultShootCooldown = shootCooldown; // Simpan cooldown normal saat mulai
        shootTimer = shootCooldown;
        isUseAutoPowerUp = false;
    }

    void Update()
    {
        if (shootTimer > 0f)
        {
            shootTimer -= Time.deltaTime;
        }

        if (isUseAutoPowerUp)
        {
            Shoot();
        }
    }

    public void OnShoot(InputValue value)
    {
        if (value.isPressed && !isUseAutoPowerUp)
        {
            Shoot();
        }
    }

    public void Shoot()
    {
        if (shootTimer <= 0f)
        {
            AudioManager.instance.PlaySFX(SfxType.tankShooting);
            Instantiate(projectile, firePoint.position, firePoint.rotation);
            shootTimer = shootCooldown; // Sekarang mengambil nilai yang sudah disesuaikan
        }
    }

    public void ActivateAutoShoot(float duration)
    {
        if (autoShootCoroutine != null)
        {
            StopCoroutine(autoShootCoroutine);
        }

        autoShootCoroutine = StartCoroutine(AutoShootSequence(duration));
    }

    private IEnumerator AutoShootSequence(float duration)
    {
        isUseAutoPowerUp = true;

        // Ubah COOLDOWN-nya menjadi sangat cepat (bukan cuma timernya)
        shootCooldown = autoShootCooldown;

        // (Opsional) Langsung paksa tembak / reset timer agar responsif
        shootTimer = shootCooldown;

        yield return new WaitForSeconds(duration);

        isUseAutoPowerUp = false;

        // Kembalikan ke cooldown normal setelah durasi habis
        shootCooldown = defaultShootCooldown;
        shootTimer = shootCooldown;

        autoShootCoroutine = null;
    }
}