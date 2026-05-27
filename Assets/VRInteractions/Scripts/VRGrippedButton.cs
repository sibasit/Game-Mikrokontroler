using System.Collections;
using UnityEngine;
using Valve.VR;

/// <summary>
/// VR gripped button. Requires VR button. This button responds to being "clicked" rather than a physical press.
/// </summary>
[RequireComponent(typeof(VRButton))]
public class VRGrippedButton : MonoBehaviour
{

    /// <summary>
    /// Animation that makes the button press down
    /// </summary>
    public Animation ButtonAnim;

    /// <summary>
    /// Button component
    /// </summary>
    VRButton Button;

    /// <summary>
    /// Action untuk mendeteksi trigger/klik di SteamVR 2.0+
    /// </summary>
    public SteamVR_Action_Boolean clickAction;

    void Start()
    {
        // Set default action jika belum diatur di Inspector. 
        // "InteractUI" adalah standar default SteamVR untuk tombol, tapi "GrabPinch" (trigger) juga umum dipakai.
        if (clickAction == null)
            clickAction = SteamVR_Input.GetAction<SteamVR_Action_Boolean>("InteractUI");
    }

    void OnEnable()
    {
        Button = GetComponent<VRButton>();
        if (Button == null)
            Debug.LogError("VRButton is null");

        Collider collider = GetComponent<Collider>();
        if (collider != null)
            collider.isTrigger = true; // This button should only work as a trigger
    }

    void OnTriggerEnter(Collider _collider)
    {
        if (Button != null && Button.Interactable == true)
            ActivateButton(_collider.attachedRigidbody);
    }

    /// <summary>
    /// Triggers the button if the controllers action key is down
    /// </summary>
    /// <param name="_controllerBody">Controller body.</param>
    public void ActivateButton(Rigidbody _controllerBody)
    {
        if (_controllerBody == null)
            return;

        SteamVR_Behaviour_Pose controller = _controllerBody.gameObject.GetComponent<SteamVR_Behaviour_Pose>();

        if (controller == null)
            return;

        // Mengecek apakah tombol trigger (atau tombol lain yang di-assign) sedang ditekan
        if (clickAction != null && clickAction.GetState(controller.inputSource) == true)
        {
            if (ButtonAnim != null)
                ButtonAnim.Play();
        }
    }
}