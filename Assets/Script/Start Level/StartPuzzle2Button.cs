using UnityEngine;

public class StartPuzzle2Button : MonoBehaviour
{
    public Puzzle2Manager puzzle2Manager;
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

        if (puzzle2Manager != null)
        {
            puzzle2Manager.StartPuzzle2();
        }
    }
}