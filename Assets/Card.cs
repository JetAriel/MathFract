using UnityEngine;
using UnityEngine.UI; // Untuk Image dan Button
using UnityEngine.EventSystems; // Untuk event klik (jika diperlukan, tapi Button.onClick sudah cukup)
using System; // Untuk IComparable (jika sorting by value, tidak dipakai langsung di sini)

public class Card : MonoBehaviour
{
    public Sprite cardFrontSprite; // Gambar depan kartu (dengan nilai pecahan, diset di Inspector)
    public Sprite cardBackSprite;  // Gambar belakang kartu (logo Math Fract, diset di Inspector)
    public Image cardImage;        // Komponen Image di kartu ini

    [Header("Nilai Pecahan")]
    public int numerator;   // Pembilang
    public int denominator; // Penyebut

    // ID Unik untuk Pasangan: Kartu dengan ID pasangan yang sama adalah pasangan yang cocok
    // Contoh: 1/2 dan 2/4 mungkin keduanya memiliki PairID = 1
    public int pairID;

    [HideInInspector] public bool isFlipped = false; // Status apakah kartu sedang terbuka
    [HideInInspector] public bool isMatched = false; // Status apakah kartu ini sudah ditemukan pasangannya

    private Button cardButton; // Komponen Button di kartu ini

    // Referensi ke MemoryGameManager (akan diisi secara otomatis oleh MemoryGameManager)
    private MemoryGameManager gameManager;

    void Awake()
    {
        cardImage = GetComponent<Image>(); // Dapatkan komponen Image dari objek ini
        cardButton = GetComponent<Button>(); // Dapatkan komponen Button dari objek ini

        // Pastikan kartu awalnya tertutup
        cardImage.sprite = cardBackSprite;
        isFlipped = false;

        // Tambahkan listener untuk klik tombol
        cardButton.onClick.AddListener(OnCardClicked);
    }

    // Metode untuk memutar kartu (menampilkan depan atau belakang)
    public void FlipCard(bool showFront)
    {
        isFlipped = showFront;
        cardImage.sprite = isFlipped ? cardFrontSprite : cardBackSprite;
        cardImage.color = new Color(1f, 1f, 1f, 1f);

        cardButton.interactable = !isFlipped && !isMatched; // Hanya bisa diklik jika tertutup dan belum cocok
    }

    // Metode yang dipanggil saat kartu diklik
    private void OnCardClicked()
    {
        // Hanya proses klik jika kartu tertutup dan belum cocok
        if (!isFlipped && !isMatched)
        {
            gameManager.CardClicked(this); // Beri tahu game manager kartu ini diklik
        }
    }

    // Metode yang dipanggil ketika kartu ini berhasil cocok dengan pasangannya
    public void SetMatched()
    {
        isMatched = true;
        cardButton.interactable = false; // Kartu yang cocok tidak bisa diklik lagi
        cardImage.color = new Color(1f, 1f, 1f, 1f);

        // Mungkin tambahkan efek visual/suara di sini
    }

    // Metode untuk mengatur referensi GameManager
    public void SetGameManager(MemoryGameManager manager)
    {
        gameManager = manager;
    }

    // Metode untuk mendapatkan nilai desimal pecahan (untuk perbandingan, opsional)
    public float GetDecimalValue()
    {
        if (denominator == 0) return 0f; // Hindari pembagian nol
        return (float)numerator / denominator;
    }

    // Metode untuk mendapatkan nilai pecahan dalam string (untuk debugging, opsional)
    public string GetFractionString()
    {
        return $"{numerator}/{denominator}";
    }
}