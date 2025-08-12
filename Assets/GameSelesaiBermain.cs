using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class GameSelesaiBermain : MonoBehaviour
{
    public TextMeshProUGUI Teks_Score;
    public TextMeshProUGUI Teks_TotalScore;

    void Start()
    {
        if (Teks_Score == null || Teks_TotalScore == null)
        {
            Debug.LogError("Teks_Score atau Teks_TotalScore belum diassign di Inspector!");
            return;
        }

        Teks_Score.text = Data.DataScore.ToString();

        string highScoreKey = "HighScore_Chapter" + Data.DataChapter;
        int previousHighScore = PlayerPrefs.GetInt(highScoreKey, 0);

        if (Data.DataScore > previousHighScore)
        {
            PlayerPrefs.SetInt(highScoreKey, Data.DataScore);
        }

        Teks_TotalScore.text = PlayerPrefs.GetInt(highScoreKey).ToString();
    }

    public void ReplayBermain()
    {
        Time.timeScale = 1f;

        if (Data.DataChapter == 0)
        {
            Debug.LogWarning("Chapter kosong, default ke Chapter 1");
            Data.DataChapter = 1;
        }

        Data.DataScore = 0;
        Data.DataLevel = 0;
        Data.CurrentMode = "Bermain";

        string sceneName = $"Chapter{Data.DataChapter}_Bermain_Level1";
        SceneManager.LoadScene(sceneName);
    }

    public void GoToMainMenu()
    {
        Time.timeScale = 1f;
        Data.DataScore = 0;
        Data.DataLevel = 0;
        Data.DataChapter = 0;
        Data.CurrentMode = "Belajar";

        SceneManager.LoadScene("MainMenu");
    }
}
