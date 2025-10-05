using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class GameSelesaiBermain : MonoBehaviour
{
    // Referensi teks untuk menampilkan skor saat ini dan skor tertinggi
    public TextMeshProUGUI Teks_Score;
    public TextMeshProUGUI Teks_TotalScore;

    // Fungsi dijalankan saat scene dimulai
    void Start()
    {
        // Pastikan referensi teks sudah diatur di Inspector
        if (Teks_Score == null || Teks_TotalScore == null)
        {
            Debug.LogError("Teks_Score atau Teks_TotalScore belum diassign di Inspector!");
            return;
        }

        // Tampilkan skor pemain dari data global
        Teks_Score.text = Data.DataScore.ToString();

        // Ambil data skor tertinggi berdasarkan chapter aktif
        string highScoreKey = "HighScore_Chapter" + Data.DataChapter;
        int previousHighScore = PlayerPrefs.GetInt(highScoreKey, 0);

        // Simpan skor baru jika lebih tinggi dari sebelumnya
        if (Data.DataScore > previousHighScore)
        {
            PlayerPrefs.SetInt(highScoreKey, Data.DataScore);
        }

        // Tampilkan skor tertinggi yang tersimpan
        Teks_TotalScore.text = PlayerPrefs.GetInt(highScoreKey).ToString();
    }

    // Fungsi untuk mengulang mode bermain dari awal chapter
    public void ReplayBermain()
    {
        Time.timeScale = 1f; // Pastikan game berjalan normal

        if (Data.DataChapter == 0)
        {
            Debug.LogWarning("Chapter kosong, default ke Chapter 1");
            Data.DataChapter = 1; // Jika belum ada chapter, pakai chapter 1
        }

        // Reset data permainan ke awal
        Data.DataScore = 0;
        Data.DataLevel = 0;
        Data.CurrentMode = "Bermain";

        // Muat ulang level pertama dari mode bermain
        string sceneName = $"Chapter{Data.DataChapter}_Bermain_Level1";
        SceneManager.LoadScene(sceneName);
    }

    // Fungsi untuk kembali ke menu utama
    public void GoToMainMenu()
    {
        Time.timeScale = 1f; // Kembalikan waktu normal
        Data.DataScore = 0;
        Data.DataLevel = 0;
        Data.DataChapter = 0;
        Data.CurrentMode = "Belajar"; // Set mode kembali ke belajar

        // Pindah ke scene menu utama
        SceneManager.LoadScene("MainMenu");
    }
}
