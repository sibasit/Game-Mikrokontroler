using UnityEngine;
using NavKeypad;

[RequireComponent(typeof(CharacterController))]
public class PCPlayer : MonoBehaviour
{
    [Header("Pengaturan Karakter")]
    public float speed = 5f;
    private float originalSpeed;
    public float mouseSensitivity = 2f;
    public Camera pcCamera;

    [Header("Pengaturan Gravitasi & Lompat")]
    public float gravity = -9.81f;
    public float jumpHeight = 1.5f;

    [Header("Sistem Ambil Barang (Grip)")]
    public Transform holdPosition; // Posisi bola saat dipegang (nanti kita buat otomatis)
    private GameObject grabbedObject = null;

    private CharacterController controller;
    private float xRotation = 0f;
    private Vector3 velocity;
    private bool isGrounded;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        Cursor.lockState = CursorLockMode.Locked;
        originalSpeed = speed;

        // Membuat titik pegangan (Hold Position) tak terlihat di depan kamera secara otomatis
        if (holdPosition == null)
        {
            GameObject hp = new GameObject("HoldPosition");
            hp.transform.SetParent(pcCamera.transform);
            hp.transform.localPosition = new Vector3(0, 0, 1.5f); // Jarak bola 1.5 meter di depan wajah
            holdPosition = hp.transform;
        }
    }

    void Update()
    {
        // 1. PERGERAKAN KARAKTER
        isGrounded = controller.isGrounded;
        if (isGrounded && velocity.y < 0) velocity.y = -2f;
        if (Input.GetButtonDown("Jump") && isGrounded) velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
        velocity.y += gravity * Time.deltaTime;

        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");
        Vector3 move = transform.right * x + transform.forward * z;

        controller.Move(((move * speed) + velocity) * Time.deltaTime);

        // 2. PERGERAKAN KAMERA (MOUSE)
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;

        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f);
        pcCamera.transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
        transform.Rotate(Vector3.up * mouseX);

        // 3. INTERAKSI KLIK & GRAB BOLA
        if (Input.GetMouseButtonDown(0))
        {
            // Jika sedang memegang bola, LEPASKAN BOLA!
            if (grabbedObject != null)
            {
                DropObject();
            }
            // Jika tangan kosong, lakukan Raycast untuk klik tombol atau mengambil bola
            else
            {
                Ray ray = pcCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));
                if (Physics.Raycast(ray, out RaycastHit hit, 3f))
                {
                    // === CEK APAKAH INI BOLA RADAR? ===
                    if (hit.collider.CompareTag("BolaRadar"))
                    {
                        GrabObject(hit.collider.gameObject);
                        return; // Stop di sini agar tidak memencet tombol lain
                    }

                    // === CEK TOMBOL-TOMBOL PUZZLE ===
                    KeypadButton tk = hit.collider.GetComponent<KeypadButton>(); if (tk != null) tk.PressButton();
                    SitOnChair kursi = hit.collider.GetComponent<SitOnChair>(); if (kursi != null) { controller.enabled = false; transform.position = kursi.seatPoint.position; controller.enabled = true; }
                    InteractiveButton ta = hit.collider.GetComponent<InteractiveButton>(); if (ta != null) ta.PressButton();

                    StartPuzzleButton tL1 = hit.collider.GetComponent<StartPuzzleButton>(); if (tL1 != null) tL1.PressStartButton();
                    StartPuzzle2Button tL2 = hit.collider.GetComponent<StartPuzzle2Button>(); if (tL2 != null) tL2.PressButton();

                    StartPuzzle3Button tsL3 = hit.collider.GetComponent<StartPuzzle3Button>(); if (tsL3 != null) tsL3.PressButton();
                    NextDigitButtonL3 tnL3 = hit.collider.GetComponent<NextDigitButtonL3>(); if (tnL3 != null) tnL3.PressNextButton();

                    StartPuzzle4Button tsL4 = hit.collider.GetComponent<StartPuzzle4Button>(); if (tsL4 != null) tsL4.PressButton();
                }
            }
        }

        if (Input.GetKeyDown(KeyCode.Escape)) Cursor.lockState = CursorLockMode.None;
    }

    // --- FUNGSI MENGAMBIL BOLA ---
    private void GrabObject(GameObject obj)
    {
        grabbedObject = obj;
        grabbedObject.transform.SetParent(holdPosition);
        grabbedObject.transform.localPosition = Vector3.zero;

        // Matikan gravitasi bola sementara saat dipegang
        Rigidbody rb = grabbedObject.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.useGravity = false;
            rb.isKinematic = true;
        }
    }

    // --- FUNGSI MELEPASKAN BOLA ---
    private void DropObject()
    {
        grabbedObject.transform.SetParent(null); // Lepas dari kamera

        // Nyalakan lagi gravitasi bola agar jatuh ke lantai
        Rigidbody rb = grabbedObject.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.useGravity = true;
            rb.isKinematic = false;
        }

        grabbedObject = null; // Kosongkan tangan
    }

    public void SetSpeedMultiplier(float multiplier) { speed = originalSpeed * multiplier; }
}