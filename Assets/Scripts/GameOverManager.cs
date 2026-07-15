using UnityEngine;
using TMPro; 
using UnityEngine.SceneManagement; 

public class GameOverManager : MonoBehaviour
{
    public TextMeshProUGUI finalScoreText;
    public TextMeshProUGUI highScoreText;
    public GameObject newRecordText;

    void Start() {
        int score = PlayerPrefs.GetInt("LastScore", 0);
        if (newRecordText != null) newRecordText.SetActive(false);
        if (score > PlayerPrefs.GetInt("HighScore", 0)) 
        {
            PlayerPrefs.SetInt("HighScore", score); 
            if (newRecordText != null) {
                newRecordText.SetActive(true); 
            }
        }

        if (finalScoreText != null) finalScoreText.text = "Score: " + score;
        if (highScoreText != null) highScoreText.text = "Best: " + PlayerPrefs.GetInt("HighScore", 0).ToString();
    }

    public void ClickRestart(){
        SceneManager.LoadScene("SampleScene"); 
    }

    public void ClickMainMenu(){
        SceneManager.LoadScene("MainMenu"); 
    }
}