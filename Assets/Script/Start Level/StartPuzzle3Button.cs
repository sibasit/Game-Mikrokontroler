using UnityEngine;

public class StartPuzzle3Button : MonoBehaviour
{
    public Puzzle3Manager puzzleManager;
    private bool hasBeenPressed = false;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            PressButton();
        }
    }

    public void PressButton()
    {
        if (hasBeenPressed) return;
        hasBeenPressed = true;

        if (puzzleManager != null)
        {
            puzzleManager.StartPuzzle3();
        }
    }
}