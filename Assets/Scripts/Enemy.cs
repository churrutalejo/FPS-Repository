
using UnityEngine;
using UnityEngine.AI;

public class Enemy : MonoBehaviour
{
    public int health = 50;
    public float speed = 2.5f;
    public int damage = 10;
    public int points = 100;
    public GameObject[] drops;
    public AudioClip deathSound;
    public float deathTime = 3f;

    NavMeshAgent agent;
    Animator anim;
    Transform player;
    float nextAttack;
    bool dead;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        anim = GetComponentInChildren<Animator>();
        agent.speed = speed;
        player = GameObject.FindGameObjectWithTag("Player").transform;
    }

    void Update()
    {
        if (dead) return;

        agent.SetDestination(player.position);
        if (Vector3.Distance(transform.position, player.position) < 2f && Time.time >= nextAttack)
        {
            nextAttack = Time.time + 1f;
            player.GetComponent<PlayerHealth>().TakeDamage(damage);
        }
    }

    public void TakeDamage(int amount)
    {
        if (dead) return;
        health -= amount;
        if (health > 0) return;

        dead = true;
        agent.enabled = false;                      
        GetComponent<Collider>().enabled = false;   
        if (anim) anim.SetTrigger("Die");

        if (drops.Length > 0)
            Instantiate(drops[Random.Range(0, drops.Length)], transform.position + Vector3.up * 0.5f, Quaternion.identity);
        if (deathSound) AudioSource.PlayClipAtPoint(deathSound, transform.position);
        GameManager.instance.EnemyKilled(points);
        Destroy(gameObject, deathTime);             
    }
}