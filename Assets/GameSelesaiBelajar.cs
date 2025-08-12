using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameSelesaiBelajar : MonoBehaviour
{
    public void ReplayBelajar()
    {
        Time.timeScale = 1f;

        if (Data.DataChapter == 0)
        {
            Debug.LogWarning("Chapter kosong, default ke Chapter 1");
            Data.DataChapter = 1;
        }

        Data.DataScore = 0;
        Data.DataLevel = 0;
        Data.CurrentMode = "Belajar";

        string sceneName = $"Chapter{Data.DataChapter}_Belajar_Level1";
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
