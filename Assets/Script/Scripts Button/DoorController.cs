using UnityEngine;

public class DoorController : MonoBehaviour
{
    // Fungsi ini dipanggil oleh Puzzle1Manager jika pemain menang
    public void OpenDoor()
    {
        // Menghilangkan pintu dari game
        gameObject.SetActive(false);

        Debug.Log("Pintu menghilang!");
    }
}