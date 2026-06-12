using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class TimerManager : MonoBehaviour
{
    public float timeRemaining = 60f;
    public TMP_Text timerText;
    public GameObject loseText;

    void Start()
    {
        loseText.SetActive(false);
    }

    void Update()
    {
        // Stop timer if player already won
        if (ScoreManager.score >= ScoreManager.instance.totalCollectibles)
            return;

        if (timeRemaining > 0)
        {
            timeRemaining -= Time.deltaTime;
            timerText.text = "Time: " + Mathf.Ceil(timeRemaining).ToString();
        }
        else
        {
            timerText.text = "Time: 0";
            loseText.SetActive(true);
        }

        
    }
}