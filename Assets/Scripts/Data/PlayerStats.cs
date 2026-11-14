using UnityEngine;

[CreateAssetMenu(fileName = "PlayerStats", menuName = "Game Data/Player Stats")]
public class PlayerStats : ScriptableObject
{
    [Header("Movement & Combat")]
    public float moveSpeed = 5f;
    public float jumpForce = 7f;
    public float shootCooldown = 0.3f;

    [Header("Health")]
    public int maxHealth = 3;
    public int invincibilityFlashes = 10;
    public float invincibilityStepDelay = 0.15f;
}