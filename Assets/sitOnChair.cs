using UnityEngine;

public class SitOnChair : MonoBehaviour
{
    [Header("Pengaturan Posisi")]
    public Transform seatPoint;
    public Transform playerVR;

    private void OnTriggerEnter(Collider other)
    {
        // Mengecek apakah yang menyentuh kursi adalah Jari VR kita (Tag "Player")
        if (other.CompareTag("Player"))
        {
            // Mematikan komponen fisik (Character Controller) sementara agar bisa diteleport
            CharacterController cc = playerVR.GetComponent<CharacterController>();
            if (cc != null) cc.enabled = false;

            // Pindahkan posisi pemain ke titik duduk
            playerVR.position = seatPoint.position;

            // Menyalakan kembali fisiknya
            if (cc != null) cc.enabled = true;
        }
    }
}