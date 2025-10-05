using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameSelesaiBelajar : MonoBehaviour
{
    // Fungsi untuk mengulang level belajar dari awal chapter
    public void ReplayBelajar()
    {
        Time.timeScale = 1f; // Pastikan waktu berjalan normal (bukan pause)

        if (Data.DataChapter == 0)
        {
            Debug.LogWarning("Chapter kosong, default ke Chapter 1");
            Data.DataChapter = 1; // Jika belum ada chapter, gunakan chapter 1
        }

        // Reset data permainan
        Data.DataScore = 0;
        Data.DataLevel = 0;
        Data.CurrentMode = "Belajar";

        // Muat ulang level pertama dari chapter yang aktif
        string sceneName = $"Chapter{Data.DataChapter}_Belajar_Level1";
        SceneManager.LoadScene(sceneName);
    }

    // Fungsi untuk kembali ke menu utama dari mode belajar
    public void GoToMainMenu()
    {
        Time.timeScale = 1f; 
        Data.DataScore = 0;
        Data.DataLevel = 0;
        Data.DataChapter = 0;
        Data.CurrentMode = "Belajar";

        // Pindah ke scene menu utama
        SceneManager.LoadScene("MainMenu");
    }
}
