using UnityEngine;

public class StartPuzzleButton : MonoBehaviour
{
    [Header("Reference")]
    public Puzzle1Manager puzzleManager;

    private bool hasBeenPressed = false; // TAMBAHAN: Pengecekan sudah ditekan atau belum

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            PressStartButton();
        }
    }

    public void PressStartButton()
    {
        // Jika sudah pernah ditekan, abaikan
        if (hasBeenPressed) return;

        // Tandai sudah ditekan
        hasBeenPressed = true;

        if (puzzleManager != null)
        {
            puzzleManager.StartPuzzle();
            Debug.Log("[START] Tombol Start ditekan!");
        }
    }
}