using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    public static int score = 0;
    public int totalCollectibles = 6;

    public static ScoreManager instance;

    public TMP_Text scoreText;
    public GameObject winText;

    public AudioClip winSound;
    private AudioSource audioSource;

    private void Awake()
    {
        instance = this;
        score = 0;
    }

    private void Start()
    {
        scoreText.text = "Score: 0";
        winText.SetActive(false);

        audioSource = FindObjectOfType<AudioSource>();
    }

    public static void AddScore()
    {
        score++;

        instance.scoreText.text = "Score: " + score;

        if (score >= instance.totalCollectibles)
        {
            if (instance.audioSource != null && instance.winSound != null)
            {
                instance.audioSource.PlayOneShot(instance.winSound);
            }

            instance.winText.SetActive(true);
            Time.timeScale = 0f;
        }
    }
}