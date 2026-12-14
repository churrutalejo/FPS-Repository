
using UnityEngine;

public class Bullet : MonoBehaviour
{
    public int damage = 25;
    bool hit;

    void Start() { Destroy(gameObject, 3f); }

    void OnCollisionEnter(Collision col)
    {
        if (hit) return;
        hit = true;
        Enemy A = col.collider.GetComponentInParent<Enemy>();
        if (A) A.TakeDamage(damage);
        Destroy(gameObject);
    }
}