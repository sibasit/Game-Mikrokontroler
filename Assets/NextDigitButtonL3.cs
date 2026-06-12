using UnityEngine;

public class NextDigitButtonL3 : MonoBehaviour
{
    public Puzzle3Manager puzzleManager;

    private float cooldownTime = 0.5f; // Jeda setengah detik anti-spam
    private float lastPressTime = 0f;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            PressNextButton();
        }
    }

    public void PressNextButton()
    {
        if (Time.time - lastPressTime < cooldownTime) return;

        lastPressTime = Time.time;

        if (puzzleManager != null)
        {
            puzzleManager.NextDigit();
        }
    }
}