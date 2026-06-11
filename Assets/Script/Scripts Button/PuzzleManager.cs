using UnityEngine;
using TMPro;
using System.Collections;
using UnityEngine.SceneManagement;

public class Puzzle1Manager : MonoBehaviour
{
    [Header("MQTT Reference")]
    public mqttManager mqttManager;

    [Header("VR UI References")]
    public TextMeshProUGUI statusText;
    // Sequence Indicators dan Material sudah dihapus karena VR tidak boleh tahu urutannya
    public GameObject successPanel;
    public GameObject failPanel;

    [Header("Win/Lose References")]
    public DoorController doorTarget;
    public float restartDelay = 3f;

    [Header("Game State")]
    public bool puzzleActive = false;

    void Start()
    {
        Debug.Log("[PUZZLE 1] Script Puzzle1Manager sudah berjalan!"); // TAMBAHKAN INI

        if (mqttManager != null)
        {
            mqttManager.OnPuzzle1SequenceReceived += HandleSequenceReceived;
            mqttManager.OnPuzzle1ResultReceived += HandleResultReceived;
        }
        else
        {
            Debug.LogError("[PUZZLE 1] Mqtt Manager BELUM DI-ASSIGN di Inspector!"); // TAMBAHKAN INI JUGA
        }
    }

    public void StartPuzzle()
    {
        mqttManager.PublishPuzzle1Start(3);
        statusText.text = "Puzzle dimulai! Dengarkan partnermu...";
    }

    public void OnVRButtonPressed(string color)
    {
        if (!puzzleActive) return;
        mqttManager.PublishPuzzle1Input(color);
        statusText.text = $"Menekan: {color.ToUpper()}";
    }

    private void HandleSequenceReceived(string[] sequence)
    {
        // VR TIDAK menampilkan urutan warna.
        // VR hanya mengetahui bahwa giliran input sudah dimulai.
        puzzleActive = true;
        statusText.text = "LED menyala di hardware! Dengarkan urutannya!";

        Debug.Log("[GAME] Urutan diterima dari ESP32, VR tidak menampilkan visual. Menunggu input...");
    }
    void Update()
    {
        // Tes menggunakan tombol Space
        if (Input.GetKeyDown(KeyCode.Space) && !puzzleActive)
        {
            Debug.Log("[DEBUG] Tombol Space ditekan, memulai puzzle...");
            StartPuzzle();
        }

        // Tes tombol warna menggunakan keyboard
        if (puzzleActive)
        {
            if (Input.GetKeyDown(KeyCode.R)) OnVRButtonPressed("red");
            if (Input.GetKeyDown(KeyCode.G)) OnVRButtonPressed("green");
            if (Input.GetKeyDown(KeyCode.B)) OnVRButtonPressed("blue");
        }
    }
    private void HandleResultReceived(bool success, string message)
    {
        if (success)
        {
            puzzleActive = false;
            successPanel.SetActive(true);
            failPanel.SetActive(false);
            statusText.text = "🎉 PUZZLE BERHASIL! Pintu terbuka!";

            if (doorTarget != null)
            {
                doorTarget.OpenDoor();
            }
        }
        else
        {
            failPanel.SetActive(true);
            successPanel.SetActive(false);
            statusText.text = "❌ KAMU MATI! Game akan restart...";

            puzzleActive = false;
            StartCoroutine(RestartGameDelay());
        }
    }

    private IEnumerator RestartGameDelay()
    {
        yield return new WaitForSeconds(restartDelay);
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    void OnDestroy()
    {
        if (mqttManager != null)
        {
            mqttManager.OnPuzzle1SequenceReceived -= HandleSequenceReceived;
            mqttManager.OnPuzzle1ResultReceived -= HandleResultReceived;
        }
    }
}