using UnityEngine;
using UnityEngine.InputSystem;
using Unity.Netcode;

public class PlayerWeapon : NetworkBehaviour
{
    [SerializeField] private GameObject defaultWeaponPrefab;
    [SerializeField] private Transform weaponHolder;

    private GameObject currentWeapon;
    private FireArm fireArm;
    public GameObject CurrentWeapon => currentWeapon;

    private NetworkVariable<float> weaponAngle = new NetworkVariable<float>(
        0f,
        NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Owner
    );

    private PlayerMovement movement;

    private void Awake()
    {
        movement = GetComponent<PlayerMovement>();
    }

    public override void OnNetworkSpawn()
    {
        EquipWeapon(defaultWeaponPrefab);  
    }

    private void Update()
    {
        if (currentWeapon == null) return;

        if (IsOwner)
        {
            Vector2 mouseDirection = movement.GetMouseDirection();
            float rotation = Mathf.Atan2(mouseDirection.y, mouseDirection.x) * Mathf.Rad2Deg;

            weaponAngle.Value = rotation;
        }

        currentWeapon.transform.rotation = Quaternion.Euler(0f, 0f, weaponAngle.Value);

        bool isLookingLeft = weaponAngle.Value > 90f || weaponAngle.Value < -90f;
        currentWeapon.transform.localScale = new Vector3(
            isLookingLeft ? -1f : 1f,
            isLookingLeft ? -1f : 1f,
            1f
        );
    }

    public void OnShoot(InputAction.CallbackContext context)
    {
        if (!IsOwner || fireArm == null) 
            return;

        if (context.performed)
            fireArm.StartShooting();

        if (context.canceled)
            fireArm.EndShooting();
    }

    [ServerRpc]
    public void ShootServerRpc(Vector3 position, Quaternion rotation)
    {
        if (fireArm == null)
            return;

        GameObject bullet = Instantiate(fireArm.BulletPrefab, position, rotation);

        bullet.GetComponent<Bullet>().SetOwner(OwnerClientId);
        bullet.GetComponent<NetworkObject>().Spawn();
    }

    private void EquipWeapon(GameObject weaponPrefab)
    {
        if (currentWeapon != null)
            Destroy(currentWeapon);

        currentWeapon = Instantiate(weaponPrefab, weaponHolder);

        currentWeapon.transform.localPosition = Vector3.zero;
        currentWeapon.transform.localRotation = Quaternion.identity;

        fireArm = currentWeapon.GetComponent<FireArm>();

        if (fireArm != null)
        {
            currentWeapon.transform.localPosition = fireArm.Offset;
            fireArm.Initialize(this);
        }
    }

    public void DisableWeapon()
    {
        if (currentWeapon != null)
            currentWeapon.SetActive(false);
    }
}
