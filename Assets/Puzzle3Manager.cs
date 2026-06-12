using UnityEngine;
using TMPro;
using NavKeypad;
using System.Collections; // WAJIB ADA UNTUK COROUTINE (JEDA WAKTU)

public class Puzzle3Manager : MonoBehaviour
{
    [Header("MQTT Reference")]
    public mqttManager mqttManager;

    [Header("VR UI & Door")]
    public DoorController exitDoor;
    public TextMeshProUGUI statusText;
    public Keypad keypadComponent;

    [Header("Game State")]
    public bool puzzleActive = false;

    private int[] secretCode = new int[5];
    private int currentIndex = 0;

    public void StartPuzzle3()
    {
        if (puzzleActive) return;

        puzzleActive = true;
        currentIndex = 0;

        // Mengacak 5 angka biner (0-7)
        for (int i = 0; i < 5; i++)
        {
            secretCode[i] = Random.Range(0, 8);
        }

        string generatedCodeStr = string.Join("", secretCode);

        // ─── MENYUNTIKKAN SANDI KE KEYPAD ───
        if (keypadComponent != null)
        {
            keypadComponent.SetCombo(generatedCodeStr);
        }
        else
        {
            Debug.LogError("[PUZZLE 3 ERROR] KEYPAD BELUM DIMASUKKAN KE INSPECTOR!");
        }

        Debug.Log("[PUZZLE 3] Sandi Terbuat: " + generatedCodeStr);

        if (statusText != null)
            statusText.text = "Level 3 Dimulai! Tekan NEXT untuk melihat Biner.";

        // 1. Kirim pesan Start dulu
        mqttManager.PublishPuzzle3Start(generatedCodeStr);

        // 2. Beri JEDA NAPAS agar Unity/MQTT tidak Crash!
        StartCoroutine(DelayShowFirstDigit());
    }

    // ==========================================
    // TAMBAHAN: FUNGSI JEDA ANTI-CRASH
    // ==========================================
    private IEnumerator DelayShowFirstDigit()
    {
        // Tunggu 0.2 detik agar jalur MQTT kosong dulu
        yield return new WaitForSeconds(0.2f);

        // Baru kirim pesan Show
        ShowCurrentDigit();
    }

    public void NextDigit()
    {
        if (!puzzleActive) return;

        currentIndex++;

        if (currentIndex >= 5)
        {
            currentIndex = 0;
        }

        ShowCurrentDigit();
    }

    private void ShowCurrentDigit()
    {
        int digitToSend = secretCode[currentIndex];

        if (statusText != null)
            statusText.text = $"Menampilkan Biner ke-{currentIndex + 1}/5";

        mqttManager.PublishPuzzle3Show(digitToSend);
    }

    public void OnKeypadSuccess()
    {
        if (!puzzleActive) return;

        puzzleActive = false;
        if (statusText != null) statusText.text = "Sandi Benar! Pintu Terbuka!";

        if (exitDoor != null) exitDoor.OpenDoor();

        mqttManager.PublishPuzzle3Stop();
        Debug.Log("[PUZZLE 3] BERHASIL! Sandi cocok, Pintu Terbuka.");
    }
}