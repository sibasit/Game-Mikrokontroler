using UnityEngine;

public class StartPuzzle4Button : MonoBehaviour
{
    [Header("Referensi Manager")]
    public Puzzle4Manager puzzleManager;

    private bool hasBeenPressed = false;

    // 1. Deteksi sentuhan fisik untuk Tangan VR
    private void OnTriggerEnter(Collider other)
    {
        // Pastikan tangan VR milikmu memiliki tag "Player"
        if (other.CompareTag("Player"))
        {
            PressButton();
        }
    }

    // 2. Fungsi utama yang akan dipanggil saat diklik/disentuh
    public void PressButton()
    {
        // Mencegah tombol diklik berkali-kali (spam)
        if (hasBeenPressed) return;

        if (puzzleManager != null)
        {
            hasBeenPressed = true;
            puzzleManager.StartPuzzle4();
            Debug.Log("[TOMBOL] Tombol Start Level 4 berhasil ditekan!");
        }
        else
        {
            // Peringatan merah jika kamu lupa memasukkan Manager ke Inspector
            Debug.LogError("[TOMBOL ERROR] Puzzle 4 Manager belum dimasukkan ke slot script tombol ini!");
        }
    }

    // Fungsi tambahan jika kamu butuh mereset tombolnya suatu saat nanti
    public void ResetButton()
    {
        hasBeenPressed = false;
    }
}