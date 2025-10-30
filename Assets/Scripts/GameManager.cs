using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEditor;

public class GameManager : MonoBehaviour
{

    public GameObject knifePrefab;
    private Vector3 spawnPos = new Vector3(0, -90f, -45f);

    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI cakeScoreText;
    public TextMeshProUGUI gameOverText;
    public TextMeshProUGUI levelCompleteText;
    public TextMeshProUGUI gameInstructionText;
    public TextMeshProUGUI bonusText;
    public Button restartButton;
    public Button nextButton;

    private int score;
    private int cakeScore;
    public bool isGameActive;

    private AudioSource knifeAudio;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartNewGame();
        knifeAudio = GetComponent<AudioSource>();
    }

    public void StartNewGame()
    {
        SpawnWeapon();
        isGameActive = true;

        score = 0;
        UpdateScore(0);

        cakeScore = 0;
        UpdateCakeScore(0);
    }

    //spawning weapon
    public void SpawnWeapon()
    { 
        Instantiate(knifePrefab, spawnPos, knifePrefab.transform.rotation);
    }

    // update score when user hits wood
    public void UpdateScore(int scoreToAdd)
    {
        score += scoreToAdd;
        scoreText.text = "Score: " + score;
    }

    // update score when user hits cake
    public void UpdateCakeScore(int scoreToAdd)
    {
        cakeScore += scoreToAdd;
        cakeScoreText.text = "" + cakeScore;
    }

    //restart game
    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    //quit game
    public void Quit()
    {
        SceneManager.LoadScene(0);
    }

    // GameOver
    public void GameOver()
    {
        isGameActive = false;
        gameOverText.gameObject.SetActive(true);

        restartButton.gameObject.SetActive(true);
    }

    // Level Completed
    public void LevelComplete()
    {
        isGameActive = false;
        levelCompleteText.gameObject.SetActive(true);

        int currentLevel = SceneManager.GetActiveScene().buildIndex;

        if(currentLevel < 5)
        {
            restartButton.gameObject.SetActive(true);
            nextButton.gameObject.SetActive(true);
        }
        else
        {
            restartButton.gameObject.SetActive(true);
            nextButton.gameObject.SetActive(false);
        }
            
    }

    public void PlaySound(AudioClip clip, float volume)
    {
        knifeAudio.clip = clip;
        knifeAudio.volume= volume;
        knifeAudio.Play();
    }
}
