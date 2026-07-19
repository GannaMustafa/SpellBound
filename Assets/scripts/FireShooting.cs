using UnityEngine;
using System.Collections;

public class FireShooting : MonoBehaviour
{
    public GameObject firePrefab;
    public Transform fireSpawnPoint;
    public float fireSpeed = 10f;
    public float fireRate = 0.5f;
    public PlayerCamera playerCamera;



    float nextFireTime = 0f;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.X) && Time.time >= nextFireTime)
        {
            StartCoroutine(DelayedShoot());

            nextFireTime = Time.time + fireRate;
        }
    }

    IEnumerator DelayedShoot()
    {
        yield return new WaitForSeconds(0.4f);

        if (fireSpawnPoint != null)
        {
            GameObject fire = Instantiate(firePrefab, fireSpawnPoint.position, fireSpawnPoint.rotation);
            Rigidbody rb = fire.GetComponent<Rigidbody>();
            rb.linearVelocity = playerCamera.transform.forward * fireSpeed;
            AudioManager.instance.PlayShootSound();
        }
    }
}