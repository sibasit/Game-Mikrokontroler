using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using Valve.VR; // Jangan lupa tambahkan namespace ini

/// <summary>
/// VR adds a grippable handle to the lever. Makes the lever attachable to the VR controller.
/// </summary>
public class VRHandle : MonoBehaviour
{

    public string Button;
    CharacterJoint HandJoint;

    private Rigidbody OldConnection;
    private bool bAttached = false;

    /// <summary>
    /// Controller that is connected to the VRHandle
    /// </summary>
    private SteamVR_Behaviour_Pose AttachedController;

    /// <summary>
    /// Object that is the spawn point of the handle joint
    /// </summary>
    public Transform HandlePosition;

    /// <summary>
    /// The joint that is spawned to connect the controller to the lever
    /// The prefab can be found in the prefabs folder
    /// </summary>
    public Transform HandleJointPrefab;

    /// <summary>
    /// Current joint object (null if there is no connection)
    /// </summary>
    private Transform JointObject;

    /// <summary>
    /// Controllers that are currently colliding with the VRHandle object
    /// </summary>
    private List<SteamVR_Behaviour_Pose> ActiveControllers = new List<SteamVR_Behaviour_Pose>();

    // Input Actions untuk SteamVR 2.0+
    public SteamVR_Action_Boolean grabAction;
    public SteamVR_Action_Vibration hapticAction;

    void Start()
    {
        // Set default actions jika belum di-assign di Inspector
        if (grabAction == null)
            grabAction = SteamVR_Input.GetAction<SteamVR_Action_Boolean>("GrabPinch"); // Bisa diganti "GrabGrip" sesuai kebutuhan

        if (hapticAction == null)
            hapticAction = SteamVR_Input.GetAction<SteamVR_Action_Vibration>("Haptic");
    }

    void OnCollisionEnter(Collision _collision)
    {
        Debug.Log("Collision entered: " + _collision.collider.gameObject.name);
        AttachTo(_collision.collider.attachedRigidbody);
    }

    void OnTriggerEnter(Collider _collider)
    {
        Rigidbody controllerBody = _collider.attachedRigidbody;
        if (controllerBody == null)
            return;

        SteamVR_Behaviour_Pose controller = controllerBody.gameObject.GetComponent<SteamVR_Behaviour_Pose>();

        if (controller != null && ActiveControllers.Contains(controller) == false)
        {
            ActiveControllers.Add(controller);
        }

        AttachTo(_collider.attachedRigidbody);
    }

    void OnCollisionExit(Collision _collision)
    {
        HandleExit(_collision.collider.attachedRigidbody);
    }

    void OnTriggerExit(Collider _collider)
    {
        HandleExit(_collider.attachedRigidbody);
    }

    void HandleExit(Rigidbody _controllerBody)
    {
        if (_controllerBody == null)
            return;

        SteamVR_Behaviour_Pose controller = _controllerBody.gameObject.GetComponent<SteamVR_Behaviour_Pose>();

        if (controller != null && ActiveControllers.Contains(controller) == true)
        {
            ActiveControllers.Remove(controller);
        }
    }

    public void AttachTo(Rigidbody _controllerBody)
    {
        if (_controllerBody == null)
            return;

        SteamVR_Behaviour_Pose controller = _controllerBody.gameObject.GetComponent<SteamVR_Behaviour_Pose>();

        if (controller == null)
            return;

        // Mengecek apakah tombol grab sedang ditekan menggunakan SteamVR Action
        if (grabAction != null && grabAction.GetState(controller.inputSource) == true && bAttached == false)
        {
            AttachTo(controller);
        }
    }

    /// <summary>
    /// Sets the breakforce of the joint that connects the controller and the lever. 
    /// </summary>
    public float breakForces = 10;

    public void AttachTo(SteamVR_Behaviour_Pose _controller)
    {
        // Trigger haptic feedback
        if (hapticAction != null)
        {
            hapticAction.Execute(0, 0.1f, 160f, 0.5f, _controller.inputSource);
        }

        AddNewJoint(_controller);
    }

    public void AddNewJoint(SteamVR_Behaviour_Pose _controller)
    {
        JointObject = (Transform)Instantiate(HandleJointPrefab, HandlePosition.position, Quaternion.identity);
        JointObject.parent = transform;
        ConfigurableJoint cj = JointObject.GetComponent<ConfigurableJoint>();
        cj.connectedBody = _controller.gameObject.GetComponent<Rigidbody>();

        FixedJoint fj = JointObject.GetComponent<FixedJoint>();
        fj.connectedBody = transform.GetComponent<Rigidbody>();

        AttachedController = _controller;
        bAttached = true;
    }

    void Update()
    {
        // Check if the controller has disconnected (tombol dilepas)
        if (bAttached == true)
        {
            if (grabAction != null && grabAction.GetState(AttachedController.inputSource) == false)
                Disconnect();

        }
        else if (bAttached == false)
        {
            // If the controller is inside the collider and they press the trigger we want to know!
            foreach (SteamVR_Behaviour_Pose controller in ActiveControllers)
            {
                if (grabAction != null && grabAction.GetState(controller.inputSource) == true)
                {
                    AttachTo(controller);
                    break; // Cegah pasang ke banyak controller di satu frame yang sama
                }
            }
        }
    }

    /// <summary>
    /// Disconnects the controller from the lever
    /// </summary>
    public void Disconnect()
    {
        if (JointObject != null)
        {
            Destroy(JointObject.gameObject);
        }

        AttachedController = null;
        bAttached = false;
    }
}