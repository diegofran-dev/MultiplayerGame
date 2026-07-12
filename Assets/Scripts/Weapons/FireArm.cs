using System.Collections;
using UnityEngine;

public class FireArm : MonoBehaviour
{
    [SerializeField] private Vector3 offset = Vector3.zero;
    [SerializeField] private Transform firePoint;

    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private GameObject muzzleFlashPrefab;

    [SerializeField] private bool isAutomatic = false;
    [SerializeField] private float fireRate = 0.5f;

    [SerializeField] private AudioClip fireSound;

    public GameObject BulletPrefab => bulletPrefab;
    public Vector3 Offset => offset;

    private float nextFireTime = 0f;
    private Coroutine shootingCoroutine;

    private PlayerWeapon ownerWeapon;
    private AudioSource audioSource;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }

    public void Initialize(PlayerWeapon weapon)
    {
        ownerWeapon = weapon;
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

    private void Shoot()
    {
        if (bulletPrefab == null || firePoint == null)
            return;

        ownerWeapon.ShootServerRpc(firePoint.position, firePoint.rotation);

        if (muzzleFlashPrefab != null)
            Instantiate(muzzleFlashPrefab, firePoint.position, firePoint.rotation, firePoint);

        if (fireSound != null)
            audioSource.PlayOneShot(fireSound);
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
