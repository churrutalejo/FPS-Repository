
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    public int health = 100;
    public AudioClip hurtSound;

    public void TakeDamage(int amount)
    {
        health = Mathf.Max(health - amount, 0);
        if (hurtSound) AudioSource.PlayClipAtPoint(hurtSound, transform.position);
        GameManager.instance.UpdateUI();
        if (health == 0) GameManager.instance.EndGame(false);
    }

    public void Heal(int amount)
    {
        health = Mathf.Min(health + amount, 100);
    }
}