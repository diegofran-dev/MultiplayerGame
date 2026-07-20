using UnityEngine;
using UnityEngine.InputSystem;
using Unity.Netcode;

public class PlayerWeapon : NetworkBehaviour
{
    [SerializeField] private GameObject[] weaponPrefabs;
    [SerializeField] private Transform weaponHolder;

    [SerializeField] private float shootDeadZone = 0.2f;
    private bool isAutoShooting;

    private GameObject currentWeapon;
    private FireArm fireArm;

    public FireArm FireArm => fireArm;

    public GameObject CurrentWeapon => currentWeapon;

    private NetworkVariable<int> currentWeaponId = new NetworkVariable<int>(
        0,
        NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Server
    );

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
        currentWeaponId.OnValueChanged += OnWeaponChanged;

        if (IsServer)
            currentWeaponId.Value = 0;

        EquipWeapon(weaponPrefabs[currentWeaponId.Value]);
    }

    public override void OnNetworkDespawn()
    {
        currentWeaponId.OnValueChanged -= OnWeaponChanged;
    }

    private void OnWeaponChanged(int previous, int current)
    {
        EquipWeapon(weaponPrefabs[current]);
    }

    private void Update()
    {
        if (currentWeapon == null)
            return;

        if (IsOwner)
        {
            Vector2 aimDirection  = movement.GetAimDirection();

            float rotation = Mathf.Atan2(
                aimDirection .y,
                aimDirection .x
            ) * Mathf.Rad2Deg;

            weaponAngle.Value = rotation;

            #if UNITY_ANDROID || UNITY_IOS

                    if (movement.LookInput.sqrMagnitude > shootDeadZone * shootDeadZone)
                        fireArm.StartShooting();
                    else
                        fireArm.EndShooting();

            #endif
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

    public void OnReload(InputAction.CallbackContext context)
    {
        if (!IsOwner || fireArm == null)
            return;

        if (context.performed)
            fireArm.Reload();
    }

    [ServerRpc]
    public void ShootServerRpc(Vector3 position, Quaternion rotation)
    {
        if (fireArm == null)
            return;

        GameObject bullet = Instantiate(
            fireArm.BulletPrefab,
            position,
            rotation
        );

        bullet.GetComponent<Bullet>().SetOwner(OwnerClientId);
        bullet.GetComponent<NetworkObject>().Spawn();

        ShootEffectsClientRpc();
    }

    [ClientRpc]
    private void ShootEffectsClientRpc()
    {
        if(fireArm != null)
            fireArm.PlayShootEffects();
    }

    public void ChangeWeapon(int weaponId)
    {
        if (!IsServer)
            return;

        if (weaponId < 0 || weaponId >= weaponPrefabs.Length)
            return;

        currentWeaponId.Value = weaponId;
    }

    public void EquipWeapon(GameObject weaponPrefab)
    {
        if (currentWeapon != null)
            Destroy(currentWeapon);

        currentWeapon = Instantiate(
            weaponPrefab,
            weaponHolder
        );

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

    public void EnableWeapon()
    {
        if (currentWeapon != null)
            currentWeapon.SetActive(true);
    }
}