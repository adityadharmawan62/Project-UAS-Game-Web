using UnityEngine;

public class SpawnPowerUp : MonoBehaviour
{
    [SerializeField] private GameObject[] powerUps;

    public void InstantiatePowerUp()
    {
        int randomPowerUp = Random.Range(0, powerUps.Length);

        GameObject powerUpItem = powerUps[randomPowerUp];
        Instantiate(powerUpItem, transform.position, Quaternion.identity);
    }
}
