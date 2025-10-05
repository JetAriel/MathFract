using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

// 🔹 Mengatur tampilan dan logika menu utama (Main Menu)
public class MainMenuManager : MonoBehaviour
{
    // Struktur untuk menyimpan elemen UI setiap chapter
    [System.Serializable]
    public class ChapterUIElements
    {
        [Header("Panel & Tombol Chapter")]
        public GameObject chapterPanel;   // Panel utama untuk setiap chapter
        public Button btnBelajar;         // Tombol untuk mode Belajar
        public Button btnBermain;         // Tombol untuk mode Bermain

        [Header("Gembok Mode (OverlayButton)")]
        public GameObject lockModeBelajar; // Ikon gembok mode Belajar
        public GameObject lockModeBermain; // Ikon gembok mode Bermain

        [Header("Overlay Kunci Seluruh Chapter")]
        public GameObject overlayKunciSeluruhChapter; // Overlay pengunci seluruh chapter
    }

    // 🔸 Menyimpan elemen UI dari semua chapter (diatur lewat Inspector)
    public ChapterUIElements[] allChaptersUI;

    // 🔸 Dipanggil saat objek aktif
    void OnEnable()
    {
        UpdateUIBasedOnProgress();
    }

    // 🔸 Dipanggil sekali saat scene dimulai
    void Start()
    {
        UpdateUIBasedOnProgress();
    }

    // 🔸 Memperbarui tampilan tombol dan kunci berdasarkan progres pemain
    public void UpdateUIBasedOnProgress()
    {
        for (int i = 0; i < allChaptersUI.Length; i++)
        {
            int chapterNum = i + 1;
            ChapterUIElements chapterUI = allChaptersUI[i];

            Debug.Log($"--- Memeriksa Chapter {chapterNum} ---");

            // Cek apakah chapter sudah terbuka
            bool chapterUnlockedMain = (chapterNum == 1) ? true : PlayerPrefs.GetInt(Data.GetChapterCompleteKey(chapterNum - 1), 0) == 1;

            // Tampilkan / sembunyikan overlay pengunci chapter
            if (chapterUI.overlayKunciSeluruhChapter != null)
                chapterUI.overlayKunciSeluruhChapter.SetActive(!chapterUnlockedMain);

            // --- Mode Belajar ---
            bool belajarModeUnlocked = chapterUnlockedMain;
            if (chapterNum > 1)
                belajarModeUnlocked = PlayerPrefs.GetInt(Data.GetChapterCompleteKey(chapterNum - 1), 0) == 1;

            // Atur tombol dan gembok mode Belajar
            if (chapterUI.btnBelajar != null)
                chapterUI.btnBelajar.interactable = chapterUnlockedMain && belajarModeUnlocked;

            if (chapterUI.lockModeBelajar != null)
                chapterUI.lockModeBelajar.SetActive(!belajarModeUnlocked);

            // --- Mode Bermain ---
            bool bermainModeUnlocked = PlayerPrefs.GetInt(Data.GetChapterModeUnlockKey(chapterNum, "Belajar"), 0) == 1;

            // Atur tombol dan gembok mode Bermain
            if (chapterUI.btnBermain != null)
                chapterUI.btnBermain.interactable = chapterUnlockedMain && bermainModeUnlocked;

            if (chapterUI.lockModeBermain != null)
                chapterUI.lockModeBermain.SetActive(!bermainModeUnlocked);
        }
    }

    // 🔸 Debug: reset semua progres PlayerPrefs dan muat ulang Main Menu
    public void ResetProgressDebug()
    {
        PlayerPrefs.DeleteAll();
        PlayerPrefs.Save();
        Debug.Log("Semua progres game telah dihapus! Muat ulang MainMenu.");
        SceneManager.LoadScene("MainMenu");
    }
}
