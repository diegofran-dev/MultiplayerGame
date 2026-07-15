using System.Collections;
using UnityEngine;

public class FireArm : MonoBehaviour
{
    [SerializeField] private string weaponName = "Pistola";
    [SerializeField] private Vector3 offset = Vector3.zero;
    [SerializeField] private Transform firePoint;

    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private GameObject muzzleFlashPrefab;

    [SerializeField] private bool isAutomatic = false;
    [SerializeField] private float fireRate = 0.5f;

    [SerializeField] private int magazineSize = 12;
    [SerializeField] private int currentMagazine = 12;
    [SerializeField] private float reloadTime = 2f;

    [SerializeField] private AudioClip fireSound;
    [SerializeField] private AudioClip reloadSound;

    public string WeaponName => weaponName;

    public GameObject BulletPrefab => bulletPrefab;
    public Vector3 Offset => offset;

    public int MagazineSize => magazineSize;
    public int CurrentMagazine => currentMagazine;

    private bool isReloading;
    private float nextFireTime = 0f;
    private Coroutine shootingCoroutine;

    private PlayerWeapon ownerWeapon;
    private PlayerInventory ownerInventory;
    private AudioSource audioSource;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }

    public void Initialize(PlayerWeapon weapon)
    {
        ownerWeapon = weapon;
        ownerInventory = weapon.GetComponent<PlayerInventory>();
    }

    private void Shoot()
    {
        if (bulletPrefab == null || firePoint == null)
            return;
        
        if (currentMagazine <= 0)
            return;

        if (isReloading)
            return;

        currentMagazine--;

        ownerWeapon.ShootServerRpc(firePoint.position, firePoint.rotation);

        if (currentMagazine <= 0)
            Reload();
    }

    public void PlayShootEffects()
    {
        if (muzzleFlashPrefab != null)
            Instantiate(muzzleFlashPrefab, firePoint.position, firePoint.rotation, firePoint);

        if (fireSound != null)
            audioSource.PlayOneShot(fireSound);
    }

    public void Reload()
    {
        if(isReloading)
            return;

        if(ownerInventory == null)
            return;

        if(currentMagazine >= magazineSize)
            return;

        StartCoroutine(ReloadRoutine());
    }

    IEnumerator ReloadRoutine()
    {
        isReloading = true;

        int bulletsNeeded = magazineSize - currentMagazine;
        int bulletsLoaded = ownerInventory.RemoveAmmo(bulletsNeeded);

        if(bulletsLoaded > 0)
            audioSource.PlayOneShot(reloadSound);

        yield return new WaitForSeconds(reloadTime);

        currentMagazine += bulletsLoaded;

        isReloading = false;
    }

    public void StartShooting()
    {
        if (Time.time < nextFireTime)
            return;

        nextFireTime = Time.time + fireRate;

        Shoot();

        if(isAutomatic && shootingCoroutine == null)
            shootingCoroutine = StartCoroutine(ShootContinuously());
    }

    IEnumerator ShootContinuously()
    {
        while (true)
        {
            yield return new WaitForSeconds(fireRate);

            Shoot();  
        }
    }

    public void EndShooting()
    {
        if(isAutomatic && shootingCoroutine != null)
        {
            StopCoroutine(shootingCoroutine);
            shootingCoroutine = null;
        }
    }
}
