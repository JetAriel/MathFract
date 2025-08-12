using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class MainMenuManager : MonoBehaviour
{
    [System.Serializable]
    public class ChapterUIElements
    {
        [Header("Panel & Tombol Chapter")]
        public GameObject chapterPanel; // GameObject induk yang menampung semua UI untuk chapter ini
        public Button btnBelajar;      // Tombol untuk mode "Belajar"
        public Button btnBermain;      // Tombol untuk mode "Bermain"

        [Header("Gembok Mode (OverlayButton)")]
        // GameObject untuk ikon gembok yang menutupi tombol "Belajar"
        public GameObject lockModeBelajar;
        // GameObject untuk ikon gembok yang menutupi tombol "Bermain"
        public GameObject lockModeBermain;

        [Header("Overlay Kunci Seluruh Chapter")]
        // GameObject (Panel/Image) yang menutupi seluruh chapter jika terkunci
        public GameObject overlayKunciSeluruhChapter;
    }

    // Array ini akan diisi di Inspector dengan elemen UI untuk setiap chapter (misal 4 chapter)
    public ChapterUIElements[] allChaptersUI;

    // Metode ini dipanggil saat GameObject aktif atau diaktifkan (misal saat scene dimuat)
    void OnEnable()
    {
        UpdateUIBasedOnProgress();
    }

    // Metode ini dipanggil sekali saat GameObject pertama kali diaktifkan
    void Start()
    {
        UpdateUIBasedOnProgress();
    }

    // Metode utama untuk memperbarui tampilan UI berdasarkan progres pemain
    public void UpdateUIBasedOnProgress()
    {
        for (int i = 0; i < allChaptersUI.Length; i++)
        {
            int chapterNum = i + 1;
            ChapterUIElements chapterUI = allChaptersUI[i];

            Debug.Log($"--- Memeriksa Chapter {chapterNum} ---");

            // Cek apakah chapter utama terkunci atau tidak
            bool chapterUnlockedMain = (chapterNum == 1) ? true : PlayerPrefs.GetInt(Data.GetChapterCompleteKey(chapterNum - 1), 0) == 1;
            Debug.Log($"Chapter {chapterNum} Unlocked Main: {chapterUnlockedMain}");

            // Tampilkan / sembunyikan overlay seluruh chapter
            if (chapterUI.overlayKunciSeluruhChapter != null)
            {
                chapterUI.overlayKunciSeluruhChapter.SetActive(!chapterUnlockedMain);
                Debug.Log($"Overlay Chapter {chapterNum} Aktif: {!chapterUnlockedMain}");
            }

            // --- MODE BELAJAR ---
            bool belajarModeUnlocked = chapterUnlockedMain; // default true untuk chapter 1
            if (chapterNum > 1)
            {
                belajarModeUnlocked = PlayerPrefs.GetInt(Data.GetChapterCompleteKey(chapterNum - 1), 0) == 1;
            }
            Debug.Log($"Belajar Mode Chapter {chapterNum} Unlocked: {belajarModeUnlocked}");

            if (chapterUI.btnBelajar != null)
            {
                bool isBelajarInteractable = chapterUnlockedMain && belajarModeUnlocked;
                chapterUI.btnBelajar.interactable = isBelajarInteractable;
                Debug.Log($"Tombol BELAJAR Chapter {chapterNum} Interactable: {isBelajarInteractable}");
            }

            if (chapterUI.lockModeBelajar != null)
            {
                chapterUI.lockModeBelajar.SetActive(!belajarModeUnlocked);
                Debug.Log($"Gembok Mode BELAJAR Chapter {chapterNum} Aktif: {!belajarModeUnlocked}");
            }

            // --- MODE BERMAIN ---
            bool bermainModeUnlocked = PlayerPrefs.GetInt(Data.GetChapterModeUnlockKey(chapterNum, "Belajar"), 0) == 1;
            Debug.Log($"Bermain Mode Chapter {chapterNum} Unlocked: {bermainModeUnlocked}");

            if (chapterUI.btnBermain != null)
            {
                bool isBermainInteractable = chapterUnlockedMain && bermainModeUnlocked;
                chapterUI.btnBermain.interactable = isBermainInteractable;
                Debug.Log($"Tombol BERMAIN Chapter {chapterNum} Interactable: {isBermainInteractable}");
            }

            if (chapterUI.lockModeBermain != null)
            {
                chapterUI.lockModeBermain.SetActive(!bermainModeUnlocked);
                Debug.Log($"Gembok Mode BERMAIN Chapter {chapterNum} Aktif: {!bermainModeUnlocked}");
            }
        }
    }



    // --- FUNGSI DEBUGGING/DEVELOPMENT ONLY ---
    // Gunakan fungsi ini untuk mereset semua progres yang tersimpan (berguna untuk testing)
    public void ResetProgressDebug()
    {
        PlayerPrefs.DeleteAll(); // Hapus semua data PlayerPrefs
        PlayerPrefs.Save(); // Simpan perubahan ke disk
        Debug.Log("Semua progres game telah dihapus! Muat ulang MainMenu.");
        SceneManager.LoadScene("MainMenu"); // Muat ulang scene MainMenu untuk refresh UI
    }
   
}
