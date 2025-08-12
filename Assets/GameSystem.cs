using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;
using System.Linq;

// Kelas untuk menyimpan data permainan yang bersifat global
public class Data
{
    public static int DataLevel, DataWaktu, DataScore, DataDarah;
    public static int DataChapter;
    public static string CurrentMode = "Belajar";
    public static int DefaultWaktu = 90;
    public static int DefaultDarah = 4;
    public static int MaxLevelsBelajar = 4;
    public static int MaxLevelsBermain = 4;
    public static int LastPlayedChapter = 1;

    // Fungsi untuk mendapatkan kunci PlayerPrefs untuk mode tertentu
    public static string GetChapterModeUnlockKey(int chapter, string mode)
    {
        return $"Chapter{chapter}_{mode}_Unlocked";
    }

    // Fungsi untuk mendapatkan kunci PlayerPrefs untuk menyimpan progres complete
    public static string GetChapterCompleteKey(int chapter)
    {
        return $"Chapter{chapter}_Complete";
    }

    // Mengecek apakah mode tertentu sudah dibuka
    public static bool IsModeUnlocked(int chapter, string mode)
    {
        if (chapter == 1 && mode == "Belajar") return true;
        if (mode == "Bermain")
        {
            return PlayerPrefs.GetInt(GetChapterModeUnlockKey(chapter, "Belajar"), 0) == 1;
        }
        if (chapter > 1)
        {
            return PlayerPrefs.GetInt(GetChapterCompleteKey(chapter - 1), 0) == 1;
        }
        return false;
    }
}

// Kelas utama untuk mengatur logika game
public class GameSystem : MonoBehaviour
{
    public static GameSystem instance;

    [Header("Data Permainan")]
    public bool GameAktif;
    public bool GameSelesai;
    public int Target;
    public int DataSaatIni;

    [Header("Pengaturan Transisi Level")]
    public float delayBeforeNextLevel = 1f;
    private bool isTransitioning = false; // Mencegah pergantian level berulang

    [Header("Komponen UI")]
    public TextMeshProUGUI Teks_Level;
    public TextMeshProUGUI Teks_Waktu;
    public TextMeshProUGUI Teks_Score;
    public RectTransform Ui_Darah;

    [Header("Obj GUI")]
    public GameObject Gui_Pause;
    public GameObject Gui_Transisi;

    [System.Serializable]
    public class DataGame
    {
        public string Nama;
        public Sprite Gambar;
    }

    [Header("Default Setting")]
    public DataGame[] DataPermainan;

    // Singleton agar GameSystem bisa diakses dari script lain
    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else if (instance != this)
        {
            Destroy(gameObject);
        }
    }

    // Inisialisasi permainan
    void Start()
    {
        GameAktif = false;
        GameSelesai = false;
        isTransitioning = false;

        // Atur waktu dan darah di level awal bermain
        if (SceneManager.GetActiveScene().name == $"Chapter{Data.DataChapter}_{Data.CurrentMode}_Level1")
        {
            if (Data.CurrentMode == "Bermain")
            {
                Data.DataWaktu = Data.DefaultWaktu;
                Data.DataDarah = Data.DefaultDarah;
            }
        }

        DataSaatIni = 0;

        // Cek apakah ini level Drag and Drop
        DragAndDropGameManager dragManager = FindObjectOfType<DragAndDropGameManager>();
        if (dragManager != null)
        {
            Target = dragManager.Drop_Tempat.Length;
        }
        else
        {
            Target = 0;
        }

        GameAktif = true;
    }

    float s;

    // Update game setiap frame
    void Update()
    {
        if (GameAktif && !GameSelesai)
        {
            // Hitung waktu untuk mode Bermain
            if (Data.CurrentMode == "Bermain")
            {
                if (Data.DataWaktu > 0)
                {
                    s += Time.deltaTime;
                    if (s >= 1)
                    {
                        Data.DataWaktu--;
                        s = 0;
                    }
                }

                // Jika waktu habis atau darah habis, game selesai
                if (Data.DataDarah <= 0 || Data.DataWaktu <= 0)
                {
                    GameAktif = false;
                    GameSelesai = true;
                    if (KumpulanSuara.instance != null) KumpulanSuara.instance.Panggil_sfx(4);
                    Gui_Transisi.GetComponent<UI_Control>().Btn_Pindah("GameSelesaiBermain");
                }
            }

            // Jika semua target telah dipenuhi, lanjut ke level berikutnya
            if (DataSaatIni >= Target && !isTransitioning)
            {
                GameSelesai = true;
                GameAktif = false;
                isTransitioning = true;
                if (KumpulanSuara.instance != null) KumpulanSuara.instance.Panggil_sfx(3);
                StartCoroutine(TransitionToNextLevelRoutine());
            }
        }
        SetInfoUI();
    }

    // Coroutine untuk delay sebelum pindah ke level berikutnya
    private IEnumerator TransitionToNextLevelRoutine()
    {
        yield return new WaitForSeconds(delayBeforeNextLevel);

        int currentModeMaxLevels = Data.CurrentMode == "Belajar" ? Data.MaxLevelsBelajar : Data.MaxLevelsBermain;

        if (Data.DataLevel < (currentModeMaxLevels - 1))
        {
            Data.DataLevel++;
            string nextLevelSceneName = $"Chapter{Data.DataChapter}_{Data.CurrentMode}_Level{(Data.DataLevel + 1)}";
            SceneManager.LoadScene(nextLevelSceneName);
        }
        else
        {
            PlayerPrefs.SetInt(Data.GetChapterModeUnlockKey(Data.DataChapter, Data.CurrentMode), 1);

            if (Data.CurrentMode == "Bermain")
            {
                bool belajarCompleted = PlayerPrefs.GetInt(Data.GetChapterModeUnlockKey(Data.DataChapter, "Belajar"), 0) == 1;
                if (belajarCompleted)
                {
                    PlayerPrefs.SetInt(Data.GetChapterCompleteKey(Data.DataChapter), 1);
                }
            }
            PlayerPrefs.Save();

            if (KumpulanSuara.instance != null) KumpulanSuara.instance.Panggil_sfx(5);
            if (KumpulanSuara.instance != null) KumpulanSuara.instance.Panggil_sfx(6);

            if (Data.CurrentMode == "Belajar")
            {
                Gui_Transisi.GetComponent<UI_Control>().Btn_Pindah("GameSelesaiBelajar");
            }
            else if (Data.CurrentMode == "Bermain")
            {
                Gui_Transisi.GetComponent<UI_Control>().Btn_Pindah("GameSelesaiBermain");
            }
            else
            {
                Gui_Transisi.GetComponent<UI_Control>().Btn_Pindah("MainMenu");
            }
        }
        isTransitioning = false;
    }

    // Fungsi untuk memperbarui tampilan UI (level, waktu, darah, skor)
    public void SetInfoUI()
    {
        if (Teks_Level != null) Teks_Level.text = (Data.DataLevel + 1).ToString();

        if (Data.CurrentMode == "Bermain")
        {
            if (Teks_Waktu != null) Teks_Waktu.gameObject.SetActive(true);
            if (Ui_Darah != null) Ui_Darah.gameObject.SetActive(true);

            int Menit = Mathf.FloorToInt(Data.DataWaktu / 60);
            int Detik = Mathf.FloorToInt(Data.DataWaktu % 60);
            if (Teks_Waktu != null) Teks_Waktu.text = Menit.ToString("00") + ":" + Detik.ToString("00");
            if (Ui_Darah != null) Ui_Darah.sizeDelta = new Vector2(219f * Data.DataDarah, 180f);
        }
        else
        {
            if (Teks_Waktu != null) Teks_Waktu.gameObject.SetActive(false);
            if (Ui_Darah != null) Ui_Darah.gameObject.SetActive(false);
        }

        if (Teks_Score != null)
        {
            if (Data.CurrentMode == "Bermain")
            {
                Teks_Score.gameObject.SetActive(true);
                Teks_Score.text = Data.DataScore.ToString();
            }
            else
            {
                Teks_Score.gameObject.SetActive(false);
            }
        }
    }

    // Fungsi untuk menampilkan atau menyembunyikan menu pause
    public void Btn_Pause(bool pause)
    {
        if (pause)
        {
            GameAktif = false;
            if (Gui_Pause != null) Gui_Pause.SetActive(true);
            Time.timeScale = 0f;
        }
        else
        {
            GameAktif = true;
            if (Gui_Pause != null) Gui_Pause.SetActive(false);
            Time.timeScale = 1f;
        }
    }
}
