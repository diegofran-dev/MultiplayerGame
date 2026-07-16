using System.Collections;
using UnityEngine;
using TMPro;

public class HUDManager : MonoBehaviour
{
    public Transform target;

    [SerializeField] private RectTransform healthBar;
    [SerializeField] private TMP_Text weaponName;
    [SerializeField] private TMP_Text bullets;
    [SerializeField] private TMP_Text ammo;

    [SerializeField] private GameObject resurrectPanel;
    [SerializeField] private TMP_Text timerText;

    private float widthBar;

    private PlayerWeapon weapon;
    private PlayerInventory inventory;
    private PlayerHealth health;

    private bool isResurrectPanelActive;

    public static HUDManager Instance {get; private set;}

    private void Awake()
    {
        if(Instance != null && Instance != this)
            Destroy(gameObject);
        else
            Instance = this;

        widthBar = healthBar.rect.width;
        resurrectPanel.SetActive(false);
    } 

    public void SetTarget(Transform target)
    {
        this.target = target;

        weapon = target.GetComponent<PlayerWeapon>();
        inventory = target.GetComponent<PlayerInventory>();
        health = target.GetComponent<PlayerHealth>();
    }

    private void Update()
    {
        if(target == null) return;

        if(health.IsDead)
        {
            if(isResurrectPanelActive)
                return;

            
            healthBar.sizeDelta = new Vector2(0, healthBar.sizeDelta.y);
            resurrectPanel.SetActive(true);
            StartCoroutine(CountdownRoutine());
            isResurrectPanelActive = true;
            return;
        }

        weaponName.text = weapon.FireArm.WeaponName;
        bullets.text = $"Balas: {weapon.FireArm.CurrentMagazine} / {weapon.FireArm.MagazineSize}";
        ammo.text = $"Munición: {inventory.CurrentAmmo} / {inventory.MaxAmmo}";

        healthBar.sizeDelta = new Vector2(widthBar * ((float)health.CurrentHealth / health.MaxHealth), healthBar.sizeDelta.y);
    }

    IEnumerator CountdownRoutine()
    {
        float timer = 10f;

        while(timer > 0)
        {
            timerText.text = timer.ToString();
            yield return new WaitForSeconds(1f);
            timer--;
        }

        resurrectPanel.SetActive(false);
        isResurrectPanelActive = false;
    }
}
