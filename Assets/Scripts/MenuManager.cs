
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    public TMP_Text statsText;
    public AudioClip menuMusic;
    [Range(0f, 1f)] public float musicVolume = 0.5f;

    void Start()
    {
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        AudioSource music = gameObject.AddComponent<AudioSource>();
        music.clip = menuMusic;
        music.loop = true;
        music.volume = musicVolume;
        music.Play();

        if (statsText)
            statsText.text = "High score: " + PlayerPrefs.GetInt("Record", 0)
                + "\nCoins: " + PlayerPrefs.GetInt("Monedas", 0)
                + "\nKills: " + PlayerPrefs.GetInt("Kills", 0);
    }

    public void Play() { SceneManager.LoadScene("Game"); }

    public void Quit()
    {
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}