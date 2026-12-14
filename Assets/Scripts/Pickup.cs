
using UnityEngine;

public class Pickup : MonoBehaviour
{
    public enum Type { Coin, Medkit, Ammo }
    public Type type;
    bool taken;

    void Start() { Destroy(gameObject, 20f); }

    void Update() { transform.Rotate(0f, 90f * Time.deltaTime, 0f, Space.World); }

    void OnTriggerEnter(Collider other)
    {
        if (taken || !other.CompareTag("Player")) return;
        taken = true;

        if (type == Type.Coin) GameManager.instance.coins++;
        if (type == Type.Medkit) other.GetComponent<PlayerHealth>().Heal(25);
        if (type == Type.Ammo) GameManager.instance.gun.AddAmmo(30);


        GameManager.instance.UpdateUI();
        GameManager.instance.PlayPickup(type);
        Destroy(gameObject);
    }
}