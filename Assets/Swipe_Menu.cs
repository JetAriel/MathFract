using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Swipe_Menu : MonoBehaviour
{
    public GameObject scrollbar;
    float scroll_pos = 0;
    float[] pos;
    float distance;

    private bool isInitialized = false;

    // --- TAMBAHAN KRUSIAL ---
    // Flag untuk memastikan posisi awal sudah diset sebelum logika Update() berjalan
    private bool hasInitialPosition = false;
    // --- AKHIR TAMBAHAN KRUSIAL ---

    void Start()
    {
        if (scrollbar == null)
        {
            Debug.LogError("[Swipe_Menu] Scrollbar belum dihubungkan di Inspector!");
            return;
        }

        pos = new float[transform.childCount];
        if (pos.Length > 1)
        {
            distance = 1f / (pos.Length - 1f);
            for (int i = 0; i < pos.Length; i++)
            {
                pos[i] = distance * i;
            }

            // Atur posisi awal hanya jika ada chapter terakhir yang valid
            if (Data.LastPlayedChapter > 1 && Data.LastPlayedChapter <= pos.Length)
            {
                int targetIndex = Data.LastPlayedChapter - 1;
                float targetPos = pos[targetIndex];
                scrollbar.GetComponent<Scrollbar>().value = targetPos;
                scroll_pos = targetPos; // Set scroll_pos juga agar Update() memulai dari posisi yang benar
                Debug.Log($"[Swipe_Menu.Start] Mengatur posisi ke Chapter {Data.LastPlayedChapter} (index {targetIndex}), value: {targetPos}");
            }
        }
        else if (pos.Length == 1)
        {
            scrollbar.GetComponent<Scrollbar>().value = 0f;
            scroll_pos = 0f;
        }
        else // Jika tidak ada anak
        {
            scroll_pos = 0f;
        }

        // Jalankan logika visual sekali di Start()
        if (pos.Length > 0)
        {
            UpdateVisuals(scrollbar.GetComponent<Scrollbar>().value);
        }

        isInitialized = true;
        hasInitialPosition = true; // Tandai bahwa posisi awal sudah disetel
    }

    // Metode yang memproses pergerakan scrollbar dan snapping
    void Update()
    {
        if (!isInitialized || scrollbar == null) return;

        pos = new float[transform.childCount];
        if (pos.Length <= 1) return;

        distance = 1f / (pos.Length - 1f);
        for (int i = 0; i < pos.Length; i++)
        {
            pos[i] = distance * i;
        }

        if (Input.GetMouseButton(0)) // Jika mouse ditekan, ikuti mouse
        {
            scroll_pos = scrollbar.GetComponent<Scrollbar>().value;
            // Saat ada interaksi mouse, izinkan snapping lagi
            hasInitialPosition = false;
        }
        else // Jika mouse tidak ditekan, lakukan snapping
        {
            if (!hasInitialPosition) // Cek flag untuk memastikan snapping tidak terjadi di awal sebelum posisi diatur
            {
                for (int i = 0; i < pos.Length; i++)
                {
                    if (scroll_pos < pos[i] + (distance / 2) && scroll_pos > pos[i] - (distance / 2))
                    {
                        scrollbar.GetComponent<Scrollbar>().value = Mathf.Lerp(scrollbar.GetComponent<Scrollbar>().value, pos[i], 0.1f);
                    }
                }
            }
        }
        UpdateVisuals(scrollbar.GetComponent<Scrollbar>().value); // Memanggil logika visual
    }

    private void UpdateVisuals(float currentScrollPos)
    {
        for (int i = 0; i < pos.Length; i++)
        {
            if (currentScrollPos < pos[i] + (distance / 2) && currentScrollPos > pos[i] - (distance / 2))
            {
                transform.GetChild(i).localScale = Vector2.Lerp(transform.GetChild(i).localScale, new Vector2(1f, 1f), 0.1f);
                for (int a = 0; a < pos.Length; a++)
                {
                    if (a != i)
                    {
                        transform.GetChild(a).localScale = Vector2.Lerp(transform.GetChild(a).localScale, new Vector2(0.8f, 0.8f), 0.1f);
                    }
                }
            }
        }
    }
}
