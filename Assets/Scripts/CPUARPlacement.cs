
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using UnityEngine.InputSystem;

public class CPUARPlacement : MonoBehaviour
{
    [Header("AR References")]
    public ARRaycastManager raycastManager;
    public GameObject cpuPrefab;
    public Camera arCamera;

    private GameObject placedCPU;

    private static readonly List<ARRaycastHit> hits =
        new List<ARRaycastHit>();

    void Update()
    {
        // Check whether the screen is touched
        if (Touchscreen.current == null)
            return;

        if (!Touchscreen.current.primaryTouch.press.wasPressedThisFrame)
            return;

        Vector2 touchPosition =
            Touchscreen.current.primaryTouch.position.ReadValue();

        // Find a detected AR plane
        if (raycastManager.Raycast(
            touchPosition,
            hits,
            TrackableType.PlaneWithinPolygon))
        {
            Pose hitPose = hits[0].pose;

            // Place the CPU only once
            if (placedCPU == null && cpuPrefab != null)
            {
                placedCPU = Instantiate(
                    cpuPrefab,
                    hitPose.position,
                    hitPose.rotation
                );

                Debug.Log("CPU Model placed successfully!");
            }
        }
    }
}
