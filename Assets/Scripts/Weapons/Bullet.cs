using UnityEngine;
using UnityEngine.InputSystem;
using Unity.Netcode;

public class Bullet : NetworkBehaviour
{
    [SerializeField] private float speed = 20f;
    [SerializeField] private float lifetime = 0.5f;

    [SerializeField] private int damage = 10;
    [SerializeField] private float knockbackForce = 5f;

    private ulong ownerClientId;
    
    private Rigidbody2D rb;

    private Camera mainCamera;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        mainCamera = Camera.main;
    }

    public override void OnNetworkSpawn()
    {
        rb.linearVelocity = transform.right * speed;

        if (IsServer)
            Invoke(nameof(DestroyBullet), lifetime);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (!IsServer) return;

        // Evitar golpear al jugador que disparó
        if (collision.TryGetComponent(out NetworkObject networkObject))
        {
            if (networkObject.OwnerClientId == ownerClientId)
                return;
        }

        if (collision.TryGetComponent(out IDamageable damageable))
        {   
            Vector2 knockbackDirection = rb.linearVelocity.normalized;

            damageable.TakeDamage(
                damage,
                knockbackDirection,
                knockbackForce
            );

            DestroyBullet();
            Destroy(gameObject);
        }
        else if (collision.CompareTag("Wall"))
        {
            DestroyBullet();
            Destroy(gameObject);
        }        
    }

    private void DestroyBullet()
    {
        if (NetworkObject != null && NetworkObject.IsSpawned)
            NetworkObject.Despawn();
    }

    public void SetOwner(ulong id)
    {
        ownerClientId = id;
    }
}
