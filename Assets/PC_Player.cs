using UnityEngine;
using NavKeypad; // Wajib agar sistem kenal dengan Keypad kamu

[RequireComponent(typeof(CharacterController))]
public class PCPlayer : MonoBehaviour
{
    [Header("Pengaturan Karakter")]
    public float speed = 5f;
    public float mouseSensitivity = 2f;
    public Camera pcCamera;

    [Header("Pengaturan Gravitasi & Lompat")]
    public float gravity = -9.81f;
    public float jumpHeight = 1.5f;

    private CharacterController controller;
    private float xRotation = 0f;

    private Vector3 velocity;
    private bool isGrounded;

    void Start()
    {
        controller = GetComponent<CharacterController>();

        // Mengunci dan menyembunyikan kursor di tengah layar
        Cursor.lockState = CursorLockMode.Locked;
    }

    void Update()
    {
        // ==========================================
        // 1. CEK SENSOR TANAH
        // ==========================================
        isGrounded = controller.isGrounded;
        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f; // Gaya tekan kecil agar sepatu nempel di lantai
        }

        // ==========================================
        // 2. INPUT LOMPAT
        // ==========================================
        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }

        // ==========================================
        // 3. TAMBAHKAN GRAVITASI KE BAWAH
        // ==========================================
        velocity.y += gravity * Time.deltaTime;

        // ==========================================
        // 4. INPUT JALAN (WASD) & GABUNGAN GERAK
        // ==========================================
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");
        Vector3 move = transform.right * x + transform.forward * z;

        // Gabungkan (Gerakan WASD * Kecepatan) + (Gerakan Jatuh/Lompat)
        Vector3 finalMove = (move * speed) + velocity;

        // Panggil perintah Move HANYA SATU KALI di sini!
        controller.Move(finalMove * Time.deltaTime);

        // ==========================================
        // 5. KAMERA MOUSE
        // ==========================================
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;

        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f);

        pcCamera.transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
        transform.Rotate(Vector3.up * mouseX);

        // ==========================================
        // 6. KLIK INTERAKSI (Keypad, Kursi, Tombol VR)
        // ==========================================
        if (Input.GetMouseButtonDown(0)) // 0 = Klik Kiri Mouse
        {
            // Menembakkan laser sejauh 3 meter dari tengah layar
            Ray ray = pcCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));
            if (Physics.Raycast(ray, out RaycastHit hit, 3f))
            {
                // Deteksi Tombol Keypad
                KeypadButton tombolKeypad = hit.collider.GetComponent<KeypadButton>();
                if (tombolKeypad != null)
                {
                    tombolKeypad.PressButton();
                }

                // Deteksi Kursi Duduk
                SitOnChair kursi = hit.collider.GetComponent<SitOnChair>();
                if (kursi != null)
                {
                    controller.enabled = false;
                    transform.position = kursi.seatPoint.position;
                    controller.enabled = true;
                }

                // Deteksi Tombol VR Animasi
                InteractiveButton tombolAnimasi = hit.collider.GetComponent<InteractiveButton>();
                if (tombolAnimasi != null)
                {
                    tombolAnimasi.PressButton();
                }
            }
        }

        // ==========================================
        // 7. MUNCULKAN MOUSE DENGAN ESCAPE
        // ==========================================
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Cursor.lockState = CursorLockMode.None;
        }
    }
}