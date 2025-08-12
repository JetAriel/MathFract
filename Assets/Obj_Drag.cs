using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro; // Untuk TextMeshProUGUI (jika digunakan pada objek yang di-drag)
using UnityEngine.Events; // Untuk UnityEvent (misalnya OnDragBenar)
using UnityEngine.UI; // Untuk komponen Image (jika objek drag/drop adalah UI Image)

public class Obj_Drag : MonoBehaviour
{
    // Variabel yang menyimpan posisi awal objek drag
    [HideInInspector] public Vector2 SavePosisi;
    // Status apakah objek drag sedang berada di atas area drop yang valid
    [HideInInspector] public bool IsDiAtasObj;

    // Referensi ke Transform objek drop tempat drag berada di atasnya
    Transform SaveObj;

    // ID dari objek drag ini, digunakan untuk mencocokkan dengan ID tempat drop
    public int ID;
    // Referensi ke TextMeshProUGUI jika objek drag memiliki teks (misalnya untuk menampilkan pecahan)
    public TextMeshProUGUI Teks;

    [Space] // Hanya untuk memisahkan properti di Inspector

    // Event yang akan dipanggil ketika objek berhasil di-drop ke tempat yang benar
    public UnityEvent OnDragBenar;

    // Referensi ke SpriteRenderer atau Image dari objek ini dan tempat drop
    private SpriteRenderer dragSpriteRenderer; // Jika objek ini SpriteRenderer (untuk 2D world space)
    private Image dragImage;                   // Jika objek ini UI Image (untuk Canvas)


    // Dipanggil sekali saat objek aktif di scene.
    void Start()
    {
        SavePosisi = transform.position; // Simpan posisi awal objek.

        // Dapatkan komponen renderer/image saat Start
        dragSpriteRenderer = GetComponent<SpriteRenderer>();
        dragImage = GetComponent<Image>();
    }

    // Dipanggil setiap frame (tidak ada logika kompleks di sini).
    void Update()
    {
    }

    // Dipanggil saat mouse pertama kali menekan objek ini.
    private void OnMouseDown()
    {
        // Panggil suara klik (ID 0)
        if (KumpulanSuara.instance != null) KumpulanSuara.instance.Panggil_sfx(0);
    }

    // Dipanggil saat mouse diangkat setelah menekan objek ini.
    private void OnMouseUp()
    {
        if (IsDiAtasObj) // Jika objek ini berada di atas tempat drop yang valid
        {
            // Dapatkan ID tempat drop dari objek tempat drop.
            Tempat_Drop tempatDropComponent = SaveObj.GetComponent<Tempat_Drop>();
            if (tempatDropComponent == null) return;

            int ID_TempatDrop = tempatDropComponent.ID;

            if (ID == ID_TempatDrop) // Jika ID objek drag cocok dengan ID tempat drop (jawaban benar)
            {
                transform.SetParent(SaveObj);
                transform.localPosition = Vector3.zero;

                if (dragSpriteRenderer != null && SaveObj.GetComponent<SpriteRenderer>() != null)
                {
                    transform.localScale = Vector3.one;
                }
                else if (dragImage != null && SaveObj.GetComponent<Image>() != null)
                {
                    RectTransform dragRect = GetComponent<RectTransform>();
                    RectTransform dropRect = SaveObj.GetComponent<RectTransform>();

                    if (dragRect != null && dropRect != null)
                    {
                        dragRect.sizeDelta = dropRect.sizeDelta;
                        transform.localScale = Vector3.one;
                        dragRect.anchoredPosition = Vector2.zero;
                    }
                }
                else
                {
                    transform.localScale = Vector3.one;
                }

                // Menonaktifkan komponen-komponen agar objek tidak bisa diinteraksi lagi
                if (SaveObj.GetComponent<SpriteRenderer>() != null) SaveObj.GetComponent<SpriteRenderer>().enabled = false;
                if (SaveObj.GetComponent<Rigidbody2D>() != null) SaveObj.GetComponent<Rigidbody2D>().simulated = false;
                if (SaveObj.GetComponent<BoxCollider2D>() != null) SaveObj.GetComponent<BoxCollider2D>().enabled = false;

                if (gameObject.GetComponent<BoxCollider2D>() != null) gameObject.GetComponent<BoxCollider2D>().enabled = false;

                // --- PERUBAHAN UTAMA DI SINI ---
                // NONAKTIFKAN script ini agar objek tidak bisa di-drag lagi
                this.enabled = false;
                // HAPUS BARIS Destroy(gameObject); yang menyebabkan objek menghilang
                // --- AKHIR PERUBAHAN UTAMA ---

                OnDragBenar.Invoke();

                if (GameSystem.instance != null)
                {
                    GameSystem.instance.DataSaatIni++;
                    Data.DataScore += 100;
                    GameSystem.instance.SetInfoUI();
                }

                DragAndDropGameManager dragManager = FindObjectOfType<DragAndDropGameManager>();
                if (dragManager != null)
                {
                    dragManager.OnDragCorrect();
                }

                if (KumpulanSuara.instance != null) KumpulanSuara.instance.Panggil_sfx(1);
            }
            else // Jika ID tidak cocok (jawaban salah)
            {
                transform.position = SavePosisi;

                if (Data.CurrentMode == "Bermain")
                {
                    Data.DataDarah--;
                    if (GameSystem.instance != null) GameSystem.instance.SetInfoUI();
                }

                if (KumpulanSuara.instance != null) KumpulanSuara.instance.Panggil_sfx(2);
            }
        }
        else
        {
            transform.position = SavePosisi;
        }
    }

    private void OnMouseDrag()
    {
        if (GameSystem.instance != null && !GameSystem.instance.GameSelesai)
        {
            Vector2 Pos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            transform.position = Pos;
        }
    }

    private void OnTriggerStay2D(Collider2D trig)
    {
        if (trig.gameObject.CompareTag("Drop"))
        {
            IsDiAtasObj = true;
            SaveObj = trig.gameObject.transform;
        }
    }

    private void OnTriggerExit2D(Collider2D trig)
    {
        if (trig.gameObject.CompareTag("Drop"))
        {
            IsDiAtasObj = false;
        }
    }
}