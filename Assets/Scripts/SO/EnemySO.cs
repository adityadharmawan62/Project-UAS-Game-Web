using System;
using UnityEngine;

[CreateAssetMenu(fileName = "Data", menuName = "ScriptableObjects/Enemy")]
public class EnemySO : ScriptableObject
{
    public string enemyName;
    public float moveSpeed;
    public float shootCooldown;
    public int health;
    public int getScored;
    public int numberShotsForBronzeBlock;

    void OnValidate()
    {
        enemyName = this.name;
    }
}
