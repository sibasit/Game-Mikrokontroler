using UnityEngine;

public class ExitTriggerL2 : MonoBehaviour
{
    public Puzzle2Manager puzzle2Manager;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            puzzle2Manager.PlayerReachExit();
        }
    }
}