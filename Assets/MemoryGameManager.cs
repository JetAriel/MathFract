using UnityEngine;
using UnityEngine.UI; // Untuk GridLayoutGroup, Image
using System.Collections; // Untuk Coroutine
using System.Collections.Generic; // Untuk List
using UnityEngine.SceneManagement; // Untuk SceneManager

public class MemoryGameManager : MonoBehaviour
{
    [Header("Kartu & Grid")]
    public Card cardPrefab; // Prefab Card.cs yang sudah Anda buat
    public Transform cardGridParent; // GameObject induk tempat kartu akan di-spawn (misal GameObject "CardGridParent")

    // Array semua sprite depan kartu yang mungkin. Seret sprite gambar depan di sini di Inspector.
    // Pastikan urutannya sesuai dengan PairID yang Anda definisikan di CardData.
    public Sprite[] cardFrontSprites;

    [Header("Pengaturan Game")]
    public float initialShowDuration = 2f; // Durasi kartu terbuka di awal
    public float comparisonDelay = 1f; // Durasi kartu tetap terbuka saat membandingkan pasangan
    public int pairsToGenerate = 2; // Jumlah pasangan yang akan dibuat (misal 2 pasang = 4 kartu)

    [Header("UI & Sistem")]
    public UI_Control uiControl; // Referensi ke UI_Control untuk transisi scene
    public GameSystem gameSystem; // Referensi ke GameSystem untuk data game
    public GameObject winPanel; // Panel yang muncul saat menang level (opsional)

    private List<Card> allCards = new List<Card>(); // Daftar semua kartu di meja
    private List<Card> flippedCards = new List<Card>(); // Kartu yang sedang terbuka
    private int matchedPairsCount = 0; // Jumlah pasangan yang sudah ditemukan
    private bool canClick = false; // Mengontrol apakah pemain bisa mengklik kartu

    void Start()
    {
        // Mencari GameSystem dan UI_Control jika belum dihubungkan di Inspector.
        if (gameSystem == null) gameSystem = FindObjectOfType<GameSystem>();
        if (uiControl == null) uiControl = FindObjectOfType<UI_Control>();
        if (winPanel != null) winPanel.SetActive(false); // Sembunyikan panel menang di awal

        SetupLevel(); // Memulai setup level permainan kartu
    }

    void SetupLevel()
    {
        // Kosongkan grid dari kartu-kartu lama jika ada
        foreach (Transform child in cardGridParent)
        {
            Destroy(child.gameObject);
        }
        allCards.Clear();
        flippedCards.Clear();
        matchedPairsCount = 0;
        canClick = false;

        // Dapatkan data pasangan kartu untuk level ini
        List<CardData> selectedCardData = GenerateCardData(pairsToGenerate);

        // --- PENTING: Set Target di GameSystem ---
        // Memberitahu GameSystem berapa jumlah pasangan yang harus ditemukan di level ini.
        if (gameSystem != null)
        {
            gameSystem.Target = pairsToGenerate; // Target adalah jumlah pasangan yang harus ditemukan
            gameSystem.DataSaatIni = 0; // Reset progres pemain di GameSystem untuk level ini
            // Debug.Log($"[MemoryGameManager Debug] GameSystem Target set to: {gameSystem.Target}"); // Debugging
            // Debug.Log($"[MemoryGameManager Debug] GameSystem DataSaatIni set to: {gameSystem.DataSaatIni}"); // Debugging
        }
        // --- AKHIR PENTING ---

        // Instansiasi kartu dan tempatkan di grid
        foreach (CardData data in selectedCardData)
        {
            Card newCard = Instantiate(cardPrefab, cardGridParent);
            newCard.SetGameManager(this); // Beri tahu kartu ini siapa manajernya
            newCard.cardFrontSprite = data.cardSprite; // Set gambar depan kartu
            newCard.numerator = data.numerator;
            newCard.denominator = data.denominator;
            newCard.pairID = data.pairID; // Set ID pasangan
            allCards.Add(newCard);
            newCard.FlipCard(false); // Kartu dimulai dalam keadaan tertutup
        }

        // Kocok posisi kartu secara visual di grid
        ShuffleCards(allCards);

        for (int i = 0; i < allCards.Count; i++)
        {
            allCards[i].transform.SetSiblingIndex(i); // Mengatur posisi kartu di Hierarchy
        }

        StartCoroutine(InitialCardRevealRoutine()); // Mulai rutin pembukaan awal kartu
    }

    // Struktur data untuk mendefinisikan informasi kartu (digunakan di GenerateCardData)
    [System.Serializable]
    public class CardData
    {
        public Sprite cardSprite; // Sprite gambar depan kartu
        public int numerator;
        public int denominator;
        public int pairID; // ID unik untuk pasangan yang senilai

        public CardData(Sprite sprite, int num, int den, int id)
        {
            cardSprite = sprite;
            numerator = num;
            denominator = den;
            pairID = id;
        }
    }

    private List<CardData> GenerateCardData(int numPairs)
    {
        List<CardData> availablePairsForLevel = new List<CardData>();

        // Dapatkan level saat ini 
        int currentLevel = Data.DataLevel;

        // set kartu berdasarkan level
        if (currentLevel == 0) // level 1
        {
 
            // PairID 1: 1/2 dan 2/4
            availablePairsForLevel.Add(new CardData(cardFrontSprites[0], 1, 2, 1));
            availablePairsForLevel.Add(new CardData(cardFrontSprites[1], 2, 4, 1));

            // PairID 2: 1/3 dan 2/6
            availablePairsForLevel.Add(new CardData(cardFrontSprites[2], 1, 3, 2));
            availablePairsForLevel.Add(new CardData(cardFrontSprites[3], 2, 6, 2));
        }
        else if (currentLevel == 1) // level 2
        {
            // PairID 3: 2/3 dan 4/6
            availablePairsForLevel.Add(new CardData(cardFrontSprites[4], 2, 3, 3));
            availablePairsForLevel.Add(new CardData(cardFrontSprites[5], 4, 6, 3));

            // PairID 4: 3/5 dan 6/10
            availablePairsForLevel.Add(new CardData(cardFrontSprites[6], 3, 5, 4));
            availablePairsForLevel.Add(new CardData(cardFrontSprites[7], 6, 10, 4));
        }
        else if (currentLevel == 2) // level 3
        {
            // PairID 5: 1/4 dan 2/8
            availablePairsForLevel.Add(new CardData(cardFrontSprites[8], 1, 4, 5)); 
            availablePairsForLevel.Add(new CardData(cardFrontSprites[9], 2, 8, 5));

            // PairID 6: 3/4 dan 6/8
            availablePairsForLevel.Add(new CardData(cardFrontSprites[10], 3, 4, 6)); 
            availablePairsForLevel.Add(new CardData(cardFrontSprites[11], 6, 8, 6));

            // PairID 7: 2/5 dan 4/10
            availablePairsForLevel.Add(new CardData(cardFrontSprites[12], 2, 5, 7)); 
            availablePairsForLevel.Add(new CardData(cardFrontSprites[13], 4, 10, 7)); 
        }
        else if (currentLevel == 3) // level 4
        {
            // PairID 8: 2/3 dan 6/9
            availablePairsForLevel.Add(new CardData(cardFrontSprites[14], 2, 3, 8)); 
            availablePairsForLevel.Add(new CardData(cardFrontSprites[15], 6, 9, 8));

            // PairID 9: 4/5 dan 8/10
            availablePairsForLevel.Add(new CardData(cardFrontSprites[16], 4, 5, 9)); 
            availablePairsForLevel.Add(new CardData(cardFrontSprites[17], 8, 10, 9));

            // PairID 10: 3/6 dan 1/2
            availablePairsForLevel.Add(new CardData(cardFrontSprites[18], 3, 6, 10)); 
            availablePairsForLevel.Add(new CardData(cardFrontSprites[19], 1, 2, 10)); 
        }
        else
        {
            // Fallback jika level tidak terdefinisi, bisa pakai set kartu default atau error
            Debug.LogWarning($"GenerateCardData: Set kartu untuk Level {currentLevel + 1} tidak ditemukan. Menggunakan set Level 1 sebagai fallback.");
            // Contoh fallback: gunakan set Level 1
            availablePairsForLevel.Add(new CardData(cardFrontSprites[0], 1, 2, 1));
            availablePairsForLevel.Add(new CardData(cardFrontSprites[1], 2, 4, 1));
            availablePairsForLevel.Add(new CardData(cardFrontSprites[2], 1, 3, 2));
            availablePairsForLevel.Add(new CardData(cardFrontSprites[3], 2, 6, 2));
        }

        // --- Logika Pemilihan Acak Pasangan dari Set yang Tersedia ---
        // Logika ini tetap sama, dia akan memilih 'numPairs' dari 'availablePairsForLevel'
        List<CardData> selectedData = new List<CardData>();
        System.Random rnd = new System.Random();

        List<int> allUniquePairIDs = new List<int>();
        foreach (var d in availablePairsForLevel) // Perhatikan: pakai availablePairsForLevel
        {
            if (!allUniquePairIDs.Contains(d.pairID))
            {
                allUniquePairIDs.Add(d.pairID);
            }
        }

        ShuffleList(allUniquePairIDs, rnd);

        List<int> chosenPairIDs = new List<int>();
        for (int i = 0; i < numPairs; i++)
        {
            if (i < allUniquePairIDs.Count)
            {
                chosenPairIDs.Add(allUniquePairIDs[i]);
            }
            else
            {
                Debug.LogWarning($"GenerateCardData: Tidak cukup pasangan unik yang tersedia ({allUniquePairIDs.Count}) untuk generate {numPairs} pasangan di Level {currentLevel + 1}. Menggunakan yang tersedia.");
                break;
            }
        }

        foreach (int id in chosenPairIDs)
        {
            foreach (var cardDataItem in availablePairsForLevel) // Perhatikan: pakai availablePairsForLevel
            {
                if (cardDataItem.pairID == id)
                {
                    selectedData.Add(cardDataItem);
                }
            }
        }

        return selectedData;
    }


    // Mengocok posisi visual kartu di grid.
    private void ShuffleCards(List<Card> list)
    {
        for (int i = 0; i < list.Count; i++)
        {
            Card temp = list[i];
            int randomIndex = Random.Range(i, list.Count);
            list[i] = list[randomIndex];
            list[randomIndex] = temp;
        }
    }

    // Mengocok daftar umum (digunakan untuk mengocok ID pasangan).
    private void ShuffleList<T>(List<T> list, System.Random rng)
    {
        int n = list.Count;
        while (n > 1)
        {
            n--;
            int k = rng.Next(n + 1);
            T value = list[k];
            list[k] = list[n];
            list[n] = value;
        }
    }


    // Rutinitas pembukaan kartu di awal game (misal 2 detik)
    private IEnumerator InitialCardRevealRoutine()
    {
        canClick = false; // Pemain tidak bisa klik saat intro
        foreach (Card card in allCards)
        {
            card.FlipCard(true); // Buka semua kartu
        }
        yield return new WaitForSeconds(initialShowDuration); // Tunggu
        foreach (Card card in allCards)
        {
            card.FlipCard(false); // Tutup semua kartu
        }
        yield return new WaitForSeconds(0.5f); // Jeda sebentar
        canClick = true; // Sekarang pemain bisa klik
    }

    // --- FUNGSI KRUSIAL: Dipanggil Card.cs saat kartu diklik ---
    public void CardClicked(Card clickedCard)
    {
        // Abaikan klik jika tidak boleh klik, kartu null, sudah cocok, atau sudah terbuka.
        if (!canClick || clickedCard == null || clickedCard.isMatched || clickedCard.isFlipped)
        {
            return;
        }

        if (KumpulanSuara.instance != null) KumpulanSuara.instance.Panggil_sfx(0); // Suara klik kartu

        clickedCard.FlipCard(true); // Buka kartu
        flippedCards.Add(clickedCard); // Masukkan ke daftar kartu terbuka

        if (flippedCards.Count == 2) // Jika ada 2 kartu terbuka, saatnya membandingkan
        {
            canClick = false; // Nonaktifkan klik saat membandingkan
            StartCoroutine(CheckMatchRoutine()); // Mulai rutin perbandingan
        }
    }

    // --- FUNGSI KRUSIAL: Rutinitas perbandingan pasangan kartu ---
    private IEnumerator CheckMatchRoutine()
    {
        yield return new WaitForSeconds(comparisonDelay); // Tunggu sebentar

        Card card1 = flippedCards[0]; // Kartu pertama
        Card card2 = flippedCards[1]; // Kartu kedua

        if (card1.pairID == card2.pairID) // Periksa kecocokan berdasarkan PairID
        {
            if (KumpulanSuara.instance != null) KumpulanSuara.instance.Panggil_sfx(1); // Suara cocok
            card1.SetMatched(); // Tandai cocok
            card2.SetMatched(); // Tandai cocok
            matchedPairsCount++; // Jumlah pasangan cocok bertambah
            gameSystem.DataSaatIni++; // Progres level (GameSystem) bertambah
            Data.DataScore += 100; // Skor pemain bertambah
            if (gameSystem != null) gameSystem.SetInfoUI(); // Update UI

            if (matchedPairsCount == pairsToGenerate) // Jika semua pasangan ditemukan (menang level)
            {
                if (KumpulanSuara.instance != null) KumpulanSuara.instance.Panggil_sfx(3); 
                yield return new WaitForSeconds(0.5f); // Jeda
                EndLevel(true); // Akhiri level (menang)
            }
        }
        else // Tidak cocok
        {
            if (KumpulanSuara.instance != null) KumpulanSuara.instance.Panggil_sfx(2); // Suara tidak cocok
            yield return new WaitForSeconds(0.5f); // Jeda
            card1.FlipCard(false); // Tutup kembali
            card2.FlipCard(false); // Tutup kembali

            Data.DataDarah--; // Darah berkurang
            if (gameSystem != null) gameSystem.SetInfoUI(); // Update UI

            if (Data.CurrentMode == "Bermain" && Data.DataDarah <= 0) // Jika kalah (mode Bermain & darah habis)
            {
                EndLevel(false); // Akhiri level (kalah)
            }
        }

        flippedCards.Clear(); 
        canClick = true; 
    }

    // --- FUNGSI KRUSIAL: Mengakhiri level (menang atau kalah) ---
    // Memberi tahu GameSystem untuk memproses perpindahan scene.
    public void EndLevel(bool win)
    {
        canClick = false;
        StopAllCoroutines();

        if (win)
        {
            if (winPanel != null) winPanel.SetActive(true);
            if (gameSystem != null)
            {
                gameSystem.GameSelesai = true;
                gameSystem.GameAktif = false;
            }
        }
        else // Kalah
        {
            if (gameSystem != null)
            {
                gameSystem.GameSelesai = true; // Tandai game selesai
                gameSystem.GameAktif = false; // Nonaktifkan game
            }

            // Panggil perpindahan scene dan suara kalah langsung dari sini
            if (uiControl != null)
            {
                uiControl.Btn_Pindah("GameSelesaiBermain"); // Pindah ke GameSelesaiBermain
            }
            if (KumpulanSuara.instance != null) KumpulanSuara.instance.Panggil_sfx(4); // Suara kalah (ID 4)
        }
    }
}