using UnityEngine;
using TMPro;

public class Puzzle4Manager : MonoBehaviour
{
    [Header("MQTT Reference")]
    public mqttManager mqttManager;

    [Header("Referensi Objek")]
    public DoorController exitDoor;
    public TextMeshProUGUI statusText;
    public Transform vrPlayer; // Masukkan Objek Camera VR atau Player Body ke sini

    [Header("Pengaturan Area & Titik Target")]
    public Collider spawnArea; // <--- BARU: Masukkan objek lantai/plane kamu ke sini
    public Transform[] targetPoints = new Transform[3];

    // ==========================================
    // BARU: URUTAN WARNA BOLA UNTUK ANIMASI LED
    // ==========================================
    [Header("Urutan Warna Bola")]
    [Tooltip("Warna LED yang akan berkedip saat bola diletakkan (red, yellow, green)")]
    public string[] ballColors = new string[3] { "red", "yellow", "green" };

    [Header("Efek Suara")]
    public AudioSource audioSource;
    public AudioClip suaraBolaBenar;
    public AudioClip suaraMenang;

    [Header("Pengaturan Jarak (Meter)")]
    public float jarakKuning = 4.0f;  // Jarak mulai kuning (dekat)
    public float jarakHijau = 1.0f;   // Jarak hijau (pas di atas target)

    private bool puzzleActive = false;
    private int currentTargetIndex = 0;

    // Timer agar tidak spam MQTT (5 kali pengiriman per detik)
    private float updateInterval = 0.2f;
    private float timer = 0f;

    public void StartPuzzle4()
    {
        if (puzzleActive) return;

        puzzleActive = true;
        currentTargetIndex = 0;

        // --- BARU: Acak posisi ketiga titik gaib di atas lantai ---
        RandomizeTargetPositions();

        if (statusText != null)
            statusText.text = $"Cari lokasi BOLA 1!";

        mqttManager.PublishPuzzle4Start();
        Debug.Log("[PUZZLE 4] Radar Kompas Dimulai!");
    }

    // ==========================================
    // FUNGSI BARU: ACAK POSISI TITIK TARGET
    // ==========================================
    private void RandomizeTargetPositions()
    {
        if (spawnArea == null)
        {
            Debug.LogWarning("[PUZZLE 4] Spawn Area belum diisi! Titik tidak bisa diacak.");
            return;
        }

        Bounds bounds = spawnArea.bounds;

        for (int i = 0; i < targetPoints.Length; i++)
        {
            // Ambil titik acak di kordinat X dan Z (kiri-kanan, maju-mundur)
            float randomX = Random.Range(bounds.min.x, bounds.max.x);
            float randomZ = Random.Range(bounds.min.z, bounds.max.z);

            // Pindahkan titik tersebut ke koordinat acak, tinggi (Y) tetap sama
            targetPoints[i].position = new Vector3(randomX, targetPoints[i].position.y, randomZ);

            Debug.Log($"[PUZZLE 4] Bola {i + 1} diacak ke posisi: X:{randomX}, Z:{randomZ}");
        }
    }

    void Update()
    {
        if (!puzzleActive || vrPlayer == null) return;

        timer += Time.deltaTime;

        // Update logika setiap 0.2 detik (mencegah lag broker)
        if (timer >= updateInterval)
        {
            timer = 0f;
            CalculateAndPublishRadar();
        }
    }

    private void CalculateAndPublishRadar()
    {
        Transform currentTarget = targetPoints[currentTargetIndex];

        // 1. HITUNG JARAK UNTUK LED (MERAH/KUNING/HIJAU)
        // Mengubah posisi 3D menjadi 2D (hanya membaca X dan Z, membuang Y)
        Vector2 playerPos2D = new Vector2(vrPlayer.position.x, vrPlayer.position.z);
        Vector2 targetPos2D = new Vector2(currentTarget.position.x, currentTarget.position.z);

        // Hitung jarak murni di atas lantai
        float distance = Vector2.Distance(playerPos2D, targetPos2D);
        string ledColor = "red"; // Default Jauh

        if (distance <= jarakHijau) ledColor = "green"; // Tepat di atasnya
        else if (distance <= jarakKuning) ledColor = "yellow"; // Mulai dekat

        // 2. HITUNG SUDUT UNTUK SERVO (0 - 180 DERAJAT)
        Vector3 dirToTarget = currentTarget.position - vrPlayer.position;
        dirToTarget.y = 0;
        Vector3 playerForward = vrPlayer.forward;
        playerForward.y = 0;

        // Menghasilkan sudut dari -180 (kiri) sampai 180 (kanan)
        float rawAngle = Vector3.SignedAngle(playerForward, dirToTarget, Vector3.up);

        // Membatasi sudut di -90 (kiri mentok) dan 90 (kanan mentok)
        float clampedAngle = Mathf.Clamp(rawAngle, -90f, 90f);

        // Konversi dari Unity (-90 ke 90) menjadi Servo (0 ke 180). 90 adalah tengah.
        // Mengubah sudut (-90 ke 90) menjadi format Servo
        int servoAngle = Mathf.RoundToInt(clampedAngle + 90f);

        // BATASI SUDUT: Jangan biarkan sampai 0 atau 180 untuk mencegah Servo macet & Brownout
        servoAngle = Mathf.Clamp(servoAngle, 10, 170);
        // Debug.Log($"[RADAR] Jarak: {distance:F2}m | Warna: {ledColor} | Servo: {servoAngle}°"); // Matikan log agar tidak spam

        // Kirim data ke ESP32
        mqttManager.PublishPuzzle4Update(ledColor, servoAngle);
    }

    public void PlaceBall()
    {
        if (!puzzleActive) return;

        // Pakai Vector2 agar konsisten mengabaikan tinggi (Y) seperti Radar
        Vector2 playerPos2D = new Vector2(vrPlayer.position.x, vrPlayer.position.z);
        Vector2 targetPos2D = new Vector2(targetPoints[currentTargetIndex].position.x, targetPoints[currentTargetIndex].position.z);
        float distance = Vector2.Distance(playerPos2D, targetPos2D);

        if (distance <= jarakHijau)
        {
            Debug.Log($"[PUZZLE 4] Bola {currentTargetIndex + 1} berhasil diletakkan!");

            // ==========================================
            // BARU: KIRIM SINYAL BERKEDIP KE ESP32
            // ==========================================
            string currentColor = "green";
            if (currentTargetIndex < ballColors.Length)
            {
                currentColor = ballColors[currentTargetIndex]; // Ambil warna sesuai urutan
            }
            mqttManager.PublishPuzzle4Success(currentColor); // Beri tahu ESP32!

            // MAIN KAN SUARA BENAR
            if (audioSource != null && suaraBolaBenar != null)
                audioSource.PlayOneShot(suaraBolaBenar);

            currentTargetIndex++;

            if (currentTargetIndex >= targetPoints.Length)
            {
                // SEMUA BOLA BERHASIL DITARUH
                puzzleActive = false;
                if (statusText != null) statusText.text = "Semua Bola Terpasang! Pintu Terbuka!";

                // ==========================================
                // BARU: KIRIM SINYAL MENANG KE ESP32
                // ==========================================
                mqttManager.PublishPuzzle4Win();

                // MAIN KAN SUARA MENANG
                if (audioSource != null && suaraMenang != null)
                    audioSource.PlayOneShot(suaraMenang);

                if (exitDoor != null) exitDoor.OpenDoor();
                mqttManager.PublishPuzzle4Stop();
            }
            else
            {
                // LANJUT BOLA BERIKUTNYA
                if (statusText != null) statusText.text = $"Cari lokasi BOLA {currentTargetIndex + 1}!";
            }
        }
    }
}