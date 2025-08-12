using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.SceneManagement;

public class DragAndDropGameManager : MonoBehaviour
{
    public GameSystem gameSystem;

    [Header("Drag & Drop Elements")]
    public Obj_TempatDrop[] Drop_Tempat;
    public Obj_Drag[] Drag_Obj;

    [Header("Pengaturan Tahap Level")]
    public GameObject Tahap1_Menyamakan;
    public GameObject Tahap2_Operasi;

    public GameObject[] Tahap1_Objects;
    public GameObject[] Tahap2_Objects;

    public Obj_Drag[] Tahap1_DragObjects;
    public Obj_Drag[] Tahap2_DragObjects;

    public int[] Tahap1_Angka;
    public int[] Tahap2_Angka;

    public enum LevelState { Tahap1_Menyamakan, Tahap2_Operasi, Standard }
    private LevelState currentLevelState;


    void Start()
    {
        if (gameSystem == null) gameSystem = FindObjectOfType<GameSystem>();

        SetupDragAndDropLevel();
    }

    void SetupDragAndDropLevel()
    {
        string sceneName = SceneManager.GetActiveScene().name;

        if (sceneName == "Chapter4_Belajar_Level3" || sceneName == "Chapter4_Belajar_Level4")
        {
            currentLevelState = LevelState.Tahap1_Menyamakan;
            SetTahapAktif(currentLevelState);

            if (gameSystem != null)
            {
                int tahap1CorrectAnswers = GetInteractiveDropObjectsCount(Tahap1_Objects);
                int tahap2CorrectAnswers = GetInteractiveDropObjectsCount(Tahap2_Objects);
                gameSystem.Target = tahap1CorrectAnswers + tahap2CorrectAnswers;
                gameSystem.DataSaatIni = 0;
                Debug.Log($"[D&D Manager DEBUG] Level '{sceneName}' dimulai di Tahap 1. Target Total: {gameSystem.Target}");
                Debug.Log($"[D&D Manager DEBUG] Target Tahap 1: {tahap1CorrectAnswers}, Target Tahap 2: {tahap2CorrectAnswers}");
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
                Debug.Log($"[D&D Manager DEBUG] Level '{sceneName}' dimulai di Mode Standard. Target: {gameSystem.Target}");
            }
        }
    }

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

    private int GetInteractiveDragObjectsCount(GameObject[] objects)
    {
        int count = 0;
        foreach (GameObject obj in objects)
        {
            if (obj != null && obj.GetComponent<Obj_Drag>() != null)
            {
                count++;
            }
        }
        return count;
    }

    // --- PERBAIKAN DI SINI ---
    // Fungsi ini sekarang menerima array Obj_Drag spesifik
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
    // --- AKHIR PERBAIKAN ---

    public void OnDragCorrect()
    {
        if (gameSystem != null)
        {
            string sceneName = SceneManager.GetActiveScene().name;
            if (sceneName == "Chapter4_Belajar_Level3" || sceneName == "Chapter4_Belajar_Level4")
            {
                int tahap1CorrectAnswers = GetInteractiveDropObjectsCount(Tahap1_Objects);

                if (currentLevelState == LevelState.Tahap1_Menyamakan && gameSystem.DataSaatIni >= tahap1CorrectAnswers)
                {
                    currentLevelState = LevelState.Tahap2_Operasi;
                    SetTahapAktif(currentLevelState);

                    int tahap2CorrectAnswers = GetInteractiveDropObjectsCount(Tahap2_Objects);
                    gameSystem.Target = tahap2CorrectAnswers;
                    gameSystem.DataSaatIni = 0;
                    Debug.Log("[D&D Manager DEBUG] Tahap 1 selesai. Beralih ke Tahap 2!");
                    Debug.Log($"[D&D Manager DEBUG] Target Tahap 2 diatur: {gameSystem.Target}");
                }
            }
        }
    }
}