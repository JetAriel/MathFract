using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class UI_Control : MonoBehaviour
{
    public bool IsTransisi, IsTidakPerlu;

    string SaveNamaScene;

    public void Awake()
    {
        if (IsTransisi && IsTidakPerlu)
        {
            gameObject.SetActive(false);
        }
    }
    public void Btn_Suara(int id)
    {
        KumpulanSuara.instance.Panggil_sfx(id);
    }
    private void ProcessChapterAndModeSelection(int chapterNumber, string mode)
    {
        Time.timeScale = 1f;

        Data.DataChapter = chapterNumber;
        Data.CurrentMode = mode;
        Data.DataLevel = 0;
        Data.DataScore = 0;

        Data.LastPlayedChapter = chapterNumber;
        Debug.Log($"[UI_Control] Data.LastPlayedChapter disetel ke: {Data.LastPlayedChapter}"); // TAMBAHAN LOG

        string firstLevelSceneName = $"Chapter{chapterNumber}_{mode}_Level1";

        Debug.Log($"Memilih Chapter {chapterNumber}, Mode {mode}. Memuat scene: {firstLevelSceneName}");

        this.gameObject.SetActive(true);
        SaveNamaScene = firstLevelSceneName;
        GetComponent<Animator>().Play("end");
    }

    // Untuk Chapter 1
    public void StartChapter1Belajar()
    {
        ProcessChapterAndModeSelection(1, "Belajar");
    }
    public void StartChapter1Bermain()
    {
        ProcessChapterAndModeSelection(1, "Bermain");
    }

    // Untuk Chapter 2
    public void StartChapter2Belajar()
    {
        ProcessChapterAndModeSelection(2, "Belajar");
    }
    public void StartChapter2Bermain()
    {
        ProcessChapterAndModeSelection(2, "Bermain");
    }

    // Untuk Chapter 3
    public void StartChapter3Belajar()
    {
        ProcessChapterAndModeSelection(3, "Belajar");
    }
    public void StartChapter3Bermain()
    {
        ProcessChapterAndModeSelection(3, "Bermain");
    }

    // Untuk Chapter 4
    public void StartChapter4Belajar()
    {
        ProcessChapterAndModeSelection(4, "Belajar");
    }
    public void StartChapter4Bermain()
    {
        ProcessChapterAndModeSelection(4, "Bermain");
    }
    public void Btn_Pindah(string namaSceneTujuan)
    {
        Time.timeScale = 1f;

        this.gameObject.SetActive(true);
        SaveNamaScene = namaSceneTujuan;
        GetComponent<Animator>().Play("end");
    }

    public void Btn_Restart()
    {
        Time.timeScale = 1f;

        SaveNamaScene = SceneManager.GetActiveScene().name;
        GetComponent<Animator>().Play("end");
    }

    public void Pindah()
    {
        SceneManager.LoadScene(SaveNamaScene);
    }

    public void Btn_KeluarGame()
    {
        Application.Quit();
    }

    // --- FUNGSI BARU UNTUK DEBUGGING/RESET PROGRES ---
    public void ClearAllProgress()
    {
        PlayerPrefs.DeleteAll(); // Hapus semua PlayerPrefs
        PlayerPrefs.Save();
        Debug.Log("Semua progres game telah dihapus!");
        // Refresh UI MainMenu jika ada, atau restart scene MainMenu
        SceneManager.LoadScene("MainMenu");
    }
}
