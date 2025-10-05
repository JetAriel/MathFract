using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;

public class DragAndDropGameManager : MonoBehaviour
{
    public GameSystem gameSystem;

    [Header("Drag & Drop Elements")]
    public Obj_TempatDrop[] Drop_Tempat;    // Tempat target untuk objek drag
    public Obj_Drag[] Drag_Obj;             // Objek yang bisa di-drag

    [Header("Pengaturan Tahap Level")]
    public GameObject Tahap1_Menyamakan;    // Panel atau grup untuk tahap 1
    public GameObject Tahap2_Operasi;       // Panel atau grup untuk tahap 2
    public GameObject[] Tahap1_Objects;     // Kumpulan objek drop di tahap 1
    public GameObject[] Tahap2_Objects;     // Kumpulan objek drop di tahap 2
    public Obj_Drag[] Tahap1_DragObjects;   // Objek drag di tahap 1
    public Obj_Drag[] Tahap2_DragObjects;   // Objek drag di tahap 2
    public int[] Tahap1_Angka;              // Nilai angka untuk drag tahap 1
    public int[] Tahap2_Angka;              // Nilai angka untuk drag tahap 2

    [Header("Pengaturan Jeda")]
    public float JedaAntarTahap = 1.0f;     // Waktu jeda sebelum pindah tahap

    // Enumerator untuk menentukan kondisi level
    public enum LevelState { Tahap1_Menyamakan, Tahap2_Operasi, Standard }
    private LevelState currentLevelState;

    private bool isTransitioning = false;   // Mencegah transisi ganda

    // Mengecek apakah level memiliki dua tahap
    private bool IsTwoStageLevel(string sceneName)
    {
        return sceneName == "Chapter4_Belajar_Level3" ||
               sceneName == "Chapter4_Belajar_Level4" ||
               sceneName == "Chapter3_Belajar_Level1" || 
               sceneName == "Chapter3_Belajar_Level3";
    }

    // Inisialisasi saat game dimulai
    void Start()
    {
        if (gameSystem == null) gameSystem = FindObjectOfType<GameSystem>();
        SetupDragAndDropLevel();
    }

    // Mengatur kondisi awal level drag & drop
    void SetupDragAndDropLevel()
    {
        string sceneName = SceneManager.GetActiveScene().name;
        isTransitioning = false;

        if (IsTwoStageLevel(sceneName))
        {
            currentLevelState = LevelState.Tahap1_Menyamakan;
            SetTahapAktif(currentLevelState);

            if (gameSystem != null)
            {
                int tahap1CorrectAnswers = GetInteractiveDropObjectsCount(Tahap1_Objects);
                int tahap2CorrectAnswers = GetInteractiveDropObjectsCount(Tahap2_Objects);
                gameSystem.Target = tahap1CorrectAnswers + tahap2CorrectAnswers;
                gameSystem.DataSaatIni = 0;
            }
        }
        else
        {
            currentLevelState = LevelState.Standard;
            SetTahapAktif(currentLevelState);

            if (gameSystem != null)
            {
                gameSystem.Target = Drop_Tempat.Length;
                gameSystem.DataSaatIni = 0;
            }
        }
    }

    // Dipanggil setiap kali pemain berhasil menaruh objek drag dengan benar
    public void OnDragCorrect()
    {
        if (gameSystem == null) return;

        string sceneName = SceneManager.GetActiveScene().name;

        // Jika level dua tahap dan tahap 1 sudah selesai, lanjut ke tahap 2
        if (IsTwoStageLevel(sceneName) && currentLevelState == LevelState.Tahap1_Menyamakan)
        {
            int tahap1CorrectAnswers = GetInteractiveDropObjectsCount(Tahap1_Objects);

            if (gameSystem.DataSaatIni >= tahap1CorrectAnswers && !isTransitioning)
            {
                isTransitioning = true;
                StartCoroutine(TransisiKeTahap2());
            }
        }
    }

    // Coroutine untuk jeda dan transisi ke tahap 2
    private IEnumerator TransisiKeTahap2()
    {
        Debug.Log("[D&D Manager DEBUG] Tahap 1 Selesai. Memulai jeda selama " + JedaAntarTahap + " detik.");
        yield return new WaitForSeconds(JedaAntarTahap);
        Debug.Log("[D&D Manager DEBUG] Jeda selesai. Mengaktifkan Tahap 2.");

        currentLevelState = LevelState.Tahap2_Operasi;
        SetTahapAktif(currentLevelState);
    }

    // Mengatur objek mana yang aktif sesuai tahap saat ini
    public void SetTahapAktif(LevelState state)
    {
        if (Tahap1_Menyamakan != null) Tahap1_Menyamakan.SetActive(state == LevelState.Tahap1_Menyamakan);
        if (Tahap2_Operasi != null) Tahap2_Operasi.SetActive(state == LevelState.Tahap2_Operasi);

        if (state == LevelState.Tahap1_Menyamakan)
        {
            SetAngkaDrag(Tahap1_DragObjects, Tahap1_Angka);
        }
        else if (state == LevelState.Tahap2_Operasi)
        {
            SetAngkaDrag(Tahap2_DragObjects, Tahap2_Angka);
        }
    }

    // Menghitung jumlah objek drop yang aktif dan bisa berinteraksi
    private int GetInteractiveDropObjectsCount(GameObject[] objects)
    {
        int count = 0;
        foreach (GameObject obj in objects)
        {
            if (obj != null && obj.GetComponent<Obj_TempatDrop>() != null)
            {
                count++;
            }
        }
        return count;
    }

    // Menetapkan angka pada setiap objek drag di tahap tertentu
    public void SetAngkaDrag(Obj_Drag[] dragObjectsToUpdate, int[] angkaSet)
    {
        for (int i = 0; i < dragObjectsToUpdate.Length; i++)
        {
            if (i < angkaSet.Length && dragObjectsToUpdate[i] != null)
            {
                if (dragObjectsToUpdate[i].Teks != null)
                {
                    dragObjectsToUpdate[i].Teks.text = angkaSet[i].ToString();
                }
            }
        }
    }
}
