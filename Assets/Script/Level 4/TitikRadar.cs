using UnityEngine;

public class TitikRadar : MonoBehaviour
{
    [Header("Masukkan Puzzle 4 Manager ke sini")]
    public Puzzle4Manager manager;

    // Fungsi ini mendeteksi jika ada objek masuk ke area titik gaib ini
    private void OnTriggerEnter(Collider other)
    {
        // Mengecek apakah yang masuk adalah Bola
        if (other.CompareTag("BolaRadar"))
        {
            if (manager != null)
            {
                // Jika ya, panggil fungsi evaluasi jarak di Manager
                manager.PlaceBall();

                // (Opsional) Matikan bola agar tidak bisa diambil lagi setelah sukses ditaruh
                // other.gameObject.SetActive(false); 
            }
        }
    }
}