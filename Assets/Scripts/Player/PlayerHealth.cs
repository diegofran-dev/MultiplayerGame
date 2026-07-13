using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerHealth : NetworkBehaviour, IDamageable
{
    [SerializeField] private int maxHealth = 100;

    private NetworkVariable<int> currentHealth = new NetworkVariable<int>(
        100, 
        NetworkVariableReadPermission.Everyone, 
        NetworkVariableWritePermission.Server
    );

    public int MaxHealth => maxHealth;
    public int CurrentHealth => currentHealth.Value;

    private PlayerInput playerInput;

    private PlayerMovement movement;
    private PlayerWeapon weapon;
    private PlayerAnimation animation;

    private void Awake()
    {
        playerInput = GetComponent<PlayerInput>();
        
        movement = GetComponent<PlayerMovement>();
        weapon = GetComponent<PlayerWeapon>();
        animation = GetComponent<PlayerAnimation>();
    }

    public override void OnNetworkSpawn()
    {
        if (IsServer)
            currentHealth.Value = maxHealth;

        currentHealth.OnValueChanged += OnHealthChanged;
    }

    public override void OnNetworkDespawn()
    {
        currentHealth.OnValueChanged -= OnHealthChanged;
    }

    private void OnHealthChanged(int previousValue, int newValue)
    {
        if (newValue <= 0)
            Die();
    }

    public void TakeDamage(int damage, Vector2 knockbackDirection, float knockbackForce)
    {
        if (!IsServer) return;

        int updatedHealth = Mathf.Clamp(currentHealth.Value - damage, 0, maxHealth);
        currentHealth.Value = updatedHealth;

        ApplyKnockbackClientRpc(knockbackDirection, knockbackForce);
    }

    [ClientRpc]
    private void ApplyKnockbackClientRpc(Vector2 direction, float force)
    {
        if (IsOwner)
            movement.ApplyKnockback(direction, force);
    }

    public void Heal(int amount)
    {
        if (!IsServer)
            return;

        int updatedHealth = Mathf.Clamp(currentHealth.Value + amount, 0, maxHealth);
        currentHealth.Value = updatedHealth;
    }

    private void Die()
    {
        movement.enabled = false;

        if(playerInput != null)
            playerInput.enabled = false;

        weapon.DisableWeapon();
        weapon.enabled = false;

        animation.PlayDeath();
    }
}