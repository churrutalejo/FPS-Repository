
using UnityEngine;
using UnityEngine.InputSystem;

public class Gun : MonoBehaviour
{
    public GameObject bulletPrefab;
    public Transform muzzle;
    public ParticleSystem muzzleParticle; 
    public float fireRate = 0.2f;
    public float bulletSpeed = 50f;
    public int ammo = 50;
    public int maxAmmo = 200;

    public void AddAmmo(int amount)
    {
        ammo = Mathf.Min(ammo + amount, maxAmmo);
    }

    public AudioClip shotSound;
    float nextShot;

    void Update()
    {
        if (Time.timeScale == 0f || ammo <= 0 || Mouse.current == null) return;
        if (!Mouse.current.leftButton.isPressed || Time.time < nextShot) return;

        nextShot = Time.time + fireRate;
        ammo--;

        if (muzzleParticle != null)
        {
            
            muzzleParticle.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            muzzleParticle.Play();
        }

        GameObject b = Instantiate(bulletPrefab, muzzle.position, muzzle.rotation);
        Collider bulletCol = b.GetComponent<Collider>();
        Collider gunCol = GetComponent<Collider>();
        if (bulletCol != null && gunCol != null)
        {
            Physics.IgnoreCollision(bulletCol, gunCol);
        }

        Rigidbody rb = b.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.linearVelocity = muzzle.forward * bulletSpeed;
        }

        if (shotSound) AudioSource.PlayClipAtPoint(shotSound, muzzle.position);
        if (GameManager.instance != null) GameManager.instance.UpdateUI();
    }
}