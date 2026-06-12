using UnityEngine;
using TMPro;
using System.Collections;
using UnityEngine.SceneManagement;

public class Puzzle2Manager : MonoBehaviour
{
    [Header("MQTT Reference")]
    public mqttManager mqttManager;

    [Header("VR Player Reference")]
    public CharacterController playerController;
    public PCPlayer pcPlayerScript;

    [Header("Door & UI References")]
    public DoorController exitDoor;
    public TextMeshProUGUI timerText;
    public GameObject failPanel;

    [Header("Game Settings")]
    public float moveThreshold = 0.5f;
    public float totalTime = 60f;
    public float latencyTolerance = 0.3f; // Toleransi delay MQTT 300ms

    private bool isPlaying = false;
    private string currentLightState = "idle";
    private float timer;
    private float redViolationTimer = 0f;

    void Start()
    {
        if (mqttManager != null)
        {
            mqttManager.OnPuzzle2StateReceived += HandleStateReceived;
        }
    }

    void Update()
    {
        if (!isPlaying) return;

        timer -= Time.deltaTime;
        if (timerText != null)
        {
            timerText.text = "Waktu: " + Mathf.CeilToInt(timer) + "s";
        }

        if (timer <= 0)
        {
            GameOver("Waktu Habis!");
            return;
        }

        // Logika Red Light dengan toleransi Latensi
        if (currentLightState == "red")
        {
            Vector3 velocity = playerController.velocity;
            float horizontalSpeed = new Vector3(velocity.x, 0, velocity.z).magnitude;

            if (horizontalSpeed > moveThreshold)
            {
                redViolationTimer += Time.deltaTime;

                // Jika bergerak melebih toleransi waktu, baru game over
                if (redViolationTimer > latencyTolerance)
                {
                    GameOver("Ketahuan Bergerak Saat Merah!");
                }
            }
            else
            {
                redViolationTimer = 0f;
            }
        }
        else
        {
            redViolationTimer = 0f;
        }
    }

    public void StartPuzzle2()
    {
        if (!isPlaying)
        {
            isPlaying = true;
            timer = totalTime;
            currentLightState = "idle";
            redViolationTimer = 0f;

            mqttManager.PublishPuzzle2Start();

            if (pcPlayerScript != null) pcPlayerScript.SetSpeedMultiplier(0f); // Freeze awal

            Debug.Log("[PUZZLE 2] Game Dimulai! Pemain dibekukan selama persiapan.");
        }
    }

    private void HandleStateReceived(string state)
    {
        currentLightState = state;
        Debug.Log("[PUZZLE 2] Status Lampu: " + state);

        if (state == "yellow_prep")
        {
            if (pcPlayerScript != null) pcPlayerScript.SetSpeedMultiplier(0f); // Freeze
        }
        else if (state == "yellow_warn" || state == "green" || state == "red")
        {
            if (pcPlayerScript != null) pcPlayerScript.SetSpeedMultiplier(0.33f); // 1/3 Speed
        }

        if (state == "timeout")
        {
            GameOver("Waktu di Hardware Habis!");
        }
    }

    public void PlayerReachExit()
    {
        if (isPlaying)
        {
            isPlaying = false;
            exitDoor.OpenDoor();

            mqttManager.PublishPuzzle2Stop();

            if (pcPlayerScript != null) pcPlayerScript.SetSpeedMultiplier(1f);

            Debug.Log("[PUZZLE 2] BERHASIL!");
        }
    }

    private void GameOver(string reason)
    {
        isPlaying = false;
        if (failPanel != null) failPanel.SetActive(true);

        mqttManager.PublishPuzzle1Input("fail_l2");

        // <--- DI SINI PEMBARUANNYA: Movement pemain jadi 0 saat kalah --->
        if (pcPlayerScript != null) pcPlayerScript.SetSpeedMultiplier(0f);

        Debug.Log("GAME OVER: " + reason);
        StartCoroutine(RestartGameDelay());
    }

    private IEnumerator RestartGameDelay()
    {
        yield return new WaitForSeconds(3f);
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    void OnDestroy()
    {
        if (mqttManager != null)
        {
            mqttManager.OnPuzzle2StateReceived -= HandleStateReceived;
        }
    }
}