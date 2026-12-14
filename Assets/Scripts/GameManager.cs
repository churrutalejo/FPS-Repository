
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    [Header("Rounds")]
    public GameObject[] enemyPrefabs;   // Normal, Rapido, Tanque
    public Transform[] spawns;
    public int totalRounds = 5;

    [Header("Player")]
    public PlayerHealth player;
    public Gun gun;
    public MonoBehaviour fpsController;

    [Header("UI")]
    public TMP_Text scoreText;
    public TMP_Text healthText, ammoText, roundText, coinsText;
    public Image healthBar;
    public GameObject deathPanel, winPanel;

    [Header("Audio")]
    public AudioClip gameMusic;
    public AudioClip victoryMusic, coinSound, ammoSound, medkitSound;
    [Range(0f, 1f)] public float musicVolume = 0.3f;

    [HideInInspector] public int coins;
    int score, kills, alive, round;
    bool ended;
    AudioSource music, sfx;

    void Awake()
    {
        instance = this;
        music = gameObject.AddComponent<AudioSource>();
        sfx = gameObject.AddComponent<AudioSource>();
    }

    void Start()
    {
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        music.clip = gameMusic;
        music.loop = true;
        music.volume = musicVolume;
        music.Play();

        StartCoroutine(Rounds());
    }

    IEnumerator Rounds()
    {
        for (round = 1; round <= totalRounds; round++)
        {
            gun.AddAmmo(40);
            UpdateUI();
            yield return new WaitForSeconds(3f);

            int total = 3 + round * 2;
            for (int i = 0; i < total; i++)
            {
                int type = Random.Range(0, Mathf.Min(round, enemyPrefabs.Length));
                Transform s = spawns[Random.Range(0, spawns.Length)];
                Instantiate(enemyPrefabs[type], s.position, s.rotation);
                alive++;
                yield return new WaitForSeconds(1f);
            }
            yield return new WaitUntil(() => alive == 0);
        }
        EndGame(true);
    }

    public void EnemyKilled(int points)
    {
        score += points;
        kills++;
        alive--;
        UpdateUI();
    }

    public void PlayPickup(Pickup.Type type)
    {
        AudioClip clip = coinSound;
        if (type == Pickup.Type.Ammo) clip = ammoSound;
        if (type == Pickup.Type.Medkit) clip = medkitSound;
        if (clip) sfx.PlayOneShot(clip);
    }

    public void UpdateUI()
    {
        if (scoreText) scoreText.text = "Points: " + score;
        if (healthText) healthText.text = "Health: " + player.health;
        if (healthBar) healthBar.fillAmount = player.health / 100f;
        if (ammoText) ammoText.text = "Ammo: " + gun.ammo;
        if (roundText) roundText.text = "Round: " + Mathf.Min(round, totalRounds);
        if (coinsText) coinsText.text = "Coins: " + coins;
    }

    public void EndGame(bool won)
    {
        if (ended) return;
        ended = true;

        PlayerPrefs.SetInt("Coins", PlayerPrefs.GetInt("Coins", 0) + coins);
        PlayerPrefs.SetInt("Kills", PlayerPrefs.GetInt("Kills", 0) + kills);
        if (score > PlayerPrefs.GetInt("Record", 0)) PlayerPrefs.SetInt("Record", score);
        PlayerPrefs.Save();

        music.Stop();
        if (won && victoryMusic) sfx.PlayOneShot(victoryMusic);

        GameObject panel = won ? winPanel : deathPanel;
        if (panel) panel.SetActive(true);

        fpsController.enabled = false;
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
    public void GoToMenu()
    {
        Debug.Log("Click en menu");
        SceneManager.LoadScene("Menu");
    }
    public void Restart() { SceneManager.LoadScene("Game"); }
    void Update()
    {
        if (!ended) return;
        if (Input.GetKeyDown(KeyCode.R)) Restart();
        if (Input.GetKeyDown(KeyCode.M)) GoToMenu();
    }

    public void QuitGame()
    {
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}