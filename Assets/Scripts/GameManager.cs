using UnityEngine;
using TMPro; 
using UnityEngine.SceneManagement;
using System.Collections; 

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public TextMeshProUGUI scoreTextDisplay;
    private float currentScore = 0f;
    public float scoreMultiplier = 10f; 

    [Header("Game State")]
    public bool isGameActive = true;


    [Header("Difficulty Scaling")]
    public float currentSpeed = 5f;     
    public float maxSpeed = 15f;        
    public float accelerationRate = 0.2f;

    [Header("Environmental Modifiers")]
    public float speedBoostMultiplier = 2f;  
    public float speedBoostDuration = 3f;   
    private bool isSpeedBoosted = false;     
    private float preBoostSpeed;        

    [Header("Dash Settings")]
    public float dashSpeedMultiplier = 3f;  
    private bool isDashSpeeding = false;   
    private float preDashSpeed;            

    [Header("Economy")]
    public TextMeshProUGUI coinTextDisplay;
    private int currentCoins = 0;   
    private int totalBankCoins = 0;  

    void Start()
    {
        totalBankCoins = PlayerPrefs.GetInt("TotalCoins", 0);
        UpdateCoinUI();
    }

    public void CollectCoin()
    {
        currentCoins++;
        UpdateCoinUI();
    }

    private void UpdateCoinUI()
    {
        if (coinTextDisplay != null)
        {
            coinTextDisplay.text = "Coins: " + currentCoins;
        }
    }

    void Awake()
    {
        if (Instance == null) Instance = this;
    }

    void Update()
    {
        if (!isGameActive) return; 
        if (!isSpeedBoosted && !isDashSpeeding && currentSpeed < maxSpeed) 
        {
            currentSpeed += accelerationRate * Time.deltaTime;
        }

        currentScore += Time.deltaTime * scoreMultiplier;
        scoreTextDisplay.text = "Score: " + Mathf.FloorToInt(currentScore).ToString();
    }

    public void StopGame()
    {
        isGameActive = false; 
        currentSpeed = 0f;  
    }

    public void StartDashSpeed()
    {
        if (!isDashSpeeding)
        {
            isDashSpeeding = true;
            preDashSpeed = currentSpeed;
            currentSpeed *= dashSpeedMultiplier;
        }
    }

    public void StopDashSpeed()
    {
        if (isDashSpeeding)
        {
            currentSpeed = preDashSpeed;
            isDashSpeeding = false;
        }
    } 

    public void TriggerGameOver()
    {
        PlayerPrefs.SetInt("LastScore", Mathf.FloorToInt(currentScore));
        PlayerPrefs.SetInt("LastRunCoins", currentCoins); 
        PlayerPrefs.SetInt("TotalCoins", totalBankCoins + currentCoins);
        
        PlayerPrefs.Save();
        SceneManager.LoadScene("GameOver"); 
    }

    public void ActivateSpeedBoost()
    {
        if (!isSpeedBoosted) 
        {
            StartCoroutine(SpeedBoostRoutine());
        }
    }

    private IEnumerator SpeedBoostRoutine()
    {
        isSpeedBoosted = true;
        preBoostSpeed = currentSpeed;      
        currentSpeed *= speedBoostMultiplier; 

        yield return new WaitForSeconds(speedBoostDuration);

        currentSpeed = preBoostSpeed;       
        isSpeedBoosted = false;
    }
}