using UnityEngine;
using TMPro;
using System.Collections;

public class FireShooting : MonoBehaviour
{
    public GameObject firePrefab;
    public Transform fireSpawnPoint;
    public float fireSpeed = 10f;
    public float fireRate = 0.5f;
    public PlayerCamera playerCamera;

    [SerializeField] private Animator animator;

    public TextMeshProUGUI bulletCountText; 
    public TextMeshProUGUI reloadText;      

    // Ammo Logic
    public int maxAmmoPerClip = 16;
    private int currentAmmo;

    private float nextFireTime = 0f;
    private float hideUITime = 0f;

    void Start()
    {
        currentAmmo = maxAmmoPerClip;
        UpdateBulletCountUI();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.X) && Time.time >= nextFireTime)
        {
            if (currentAmmo > 0)
            {
                animator.SetTrigger("Shoot");
                StartCoroutine(DelayedShoot());
                nextFireTime = Time.time + fireRate;

                currentAmmo--;
                UpdateBulletCountUI();

                if (reloadText != null) reloadText.gameObject.SetActive(false);
            }
            else
            {
                UpdateReloadUI();
                hideUITime = Time.time + 4f;
            }
        }

        if (Input.GetKeyDown(KeyCode.R))
        {
            int reserveAmmo = GameManager.Instance.inventory;

            if (reserveAmmo > 0 && currentAmmo < maxAmmoPerClip)
            {
                animator.SetTrigger("Reload");

                int ammoNeeded = maxAmmoPerClip - currentAmmo;
                int amountToReload = Mathf.Min(ammoNeeded, reserveAmmo);

                currentAmmo += amountToReload;
                GameManager.Instance.inventory -= amountToReload;

                UpdateBulletCountUI();

                if (reloadText != null) reloadText.gameObject.SetActive(false);
            }
        }

        if (Time.time > hideUITime && reloadText != null && reloadText.gameObject.activeSelf)
        {
            reloadText.gameObject.SetActive(false);
        }
    }

    IEnumerator DelayedShoot()
    {
        yield return new WaitForSeconds(0.4f);
        if (fireSpawnPoint != null && playerCamera != null)
        {
            GameObject fire = Instantiate(firePrefab, fireSpawnPoint.position, fireSpawnPoint.rotation);
            Rigidbody rb = fire.GetComponent<Rigidbody>();
            if (rb != null)
            {
                rb.linearVelocity = playerCamera.transform.forward * fireSpeed;
            }
            AudioManager.instance.PlayShootSound();
        }
    }

    private void UpdateReloadUI()
    {
        if (reloadText != null)
        {
            reloadText.gameObject.SetActive(true);
            reloadText.text = "Press R to reload";
        }
    }

    public void UpdateBulletCountUI()
    {
        if (bulletCountText != null)
        {
            bulletCountText.text = currentAmmo.ToString()+" / "+maxAmmoPerClip.ToString();
        }
    }
}