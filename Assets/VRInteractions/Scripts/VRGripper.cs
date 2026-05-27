using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using Valve.VR;

/// <summary>
/// VR gripper. Component goes on the controller. It is used to make physics joint connections with objects in the scene. Also handles haptic feedback along those connections
/// </summary>
public class VRGripper : MonoBehaviour
{
    /// <summary>
    /// The current controller this component is attached to.
    /// </summary>
    SteamVR_Behaviour_Pose CurrentController;

    /// <summary>
    /// Optional audio source for playing surface hits
    /// </summary>
    AudioSource CurrentAudio;

    /// <summary>
    /// List of controllers used by VRInteractable
    /// </summary>
    private static List<SteamVR_Behaviour_Pose> ControllerList = new List<SteamVR_Behaviour_Pose>();

    /// <summary>
    /// Haptic Action define untuk SteamVR 2.0+
    /// </summary>
    public SteamVR_Action_Vibration hapticAction;

    /// <summary>
    /// Gets the controllers currently managed by grippers
    /// </summary>
    public static List<SteamVR_Behaviour_Pose> GetControllers()
    {
        return new List<SteamVR_Behaviour_Pose>(ControllerList);
    }

    void OnEnable()
    {
        // Cache local components
        CurrentController = GetComponent<SteamVR_Behaviour_Pose>();
        CurrentAudio = GetComponent<AudioSource>();

        // Jika hapticAction belum di-assign, coba ambil aksi default "Haptic" dari SteamVR
        if (hapticAction == null)
        {
            hapticAction = SteamVR_Input.GetAction<SteamVR_Action_Vibration>("Haptic");
        }

        // Add this controller to the static list
        if (ControllerList.Contains(CurrentController) == false)
            ControllerList.Add(CurrentController);
    }

    void OnDisable()
    {
        // When the controller is disabled it need to be removed from the static list
        if (ControllerList.Contains(CurrentController) == true)
            ControllerList.Remove(CurrentController);
    }

    private bool isColliding = false;
    private bool isGripping = false;

    public float VibrationLength = 0.1f;
    public float HapticPulseStrength = 0.5f;

    void OnCollisionEnter(Collision _collision)
    {
        Debug.Log("Colliding Dfsdf");

        if (isColliding == false && isGripping == false)
        {
            HapticVibration(HapticPulseStrength, VibrationLength);

            if (CurrentAudio != null)
                CurrentAudio.Play();

            isColliding = true;
        }
    }

    void OnCollisionExit(Collision _collision)
    {
        isColliding = false;
    }

    /// <summary>
    /// Vibrates the controller menggunakan API SteamVR 2.0+
    /// </summary>
    public void HapticVibration(float strength, float duration)
    {
        if (hapticAction != null && CurrentController != null)
        {
            // Parameter Execute: (secondsFromNow, durationSeconds, frequency, amplitude, inputSource)
            // Frekuensi 160f adalah standar yang baik untuk getaran.
            strength = Mathf.Clamp(strength, 0, 1);
            hapticAction.Execute(0, duration, 160f, strength, CurrentController.inputSource);
        }
    }
}