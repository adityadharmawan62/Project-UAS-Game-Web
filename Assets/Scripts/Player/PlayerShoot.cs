using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerShoot : MonoBehaviour
{
    [SerializeField] private Transform firePoint;
    [SerializeField] private GameObject projectile;
    
    [SerializeField] private float shootCooldown;

    private float shootTimer;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        shootTimer = shootCooldown;
    }

    // Update is called once per frame
    void Update()
    {
        if (shootTimer > 0f)
        {
            shootTimer -= Time.deltaTime;
        }
    }

    public void OnShoot(InputValue value)
    {
        if (value.isPressed)
        {
            Shoot();
        }
    }

    public void Shoot()
    {
        if (shootTimer <= 0f)
        {
            Instantiate(projectile, firePoint.position, firePoint.rotation);
            shootTimer = shootCooldown;
        }
    }
}
