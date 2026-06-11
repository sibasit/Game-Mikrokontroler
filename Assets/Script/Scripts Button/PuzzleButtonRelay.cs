using UnityEngine;

public class PuzzleButtonRelay : MonoBehaviour
{
    [Header("Warna tombol ini (harus sesuai ESP32: red, green, blue)")]
    public string buttonColor = "red";

    private Puzzle1Manager puzzleManager;

    // ===== TAMBAHAN: SISTEM COOLDOWN ANTI-SPAM =====
    private float cooldownTime = 0.75f; // Jeda 0.75 detik agar tidak spam. Sesuaikan jika perlu.
    private float lastPressTime = 0f;
    // ================================================

    void Start()
    {
        puzzleManager = FindObjectOfType<Puzzle1Manager>();

        var keypadButton = GetComponent<NavKeypad.KeypadButton>();
        if (keypadButton != null)
        {
            keypadButton.onButtonPressed.AddListener(OnKeypadButtonPressed);
        }
    }

    public void OnKeypadButtonPressed(string valueFromKeypad)
    {
        if (puzzleManager != null && puzzleManager.puzzleActive)
        {
            // ===== TAMBAHAN: CEK COOLDOWN =====
            // Jika waktu sekarang dikurangi waktu terakhir tekan MASIH KURANG dari cooldown, abaikan
            if (Time.time - lastPressTime < cooldownTime)
            {
                Debug.Log("[BLOCKED] Tombol " + buttonColor + " diblokir karena terlalu cepat (Spam)!");
                return;
            }
            // ==================================

            // Jika lolos cooldown, catat waktunya dan kirim pesan
            lastPressTime = Time.time;
            puzzleManager.OnVRButtonPressed(buttonColor);
        }
    }
}