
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
        Vector2 touchPosition;

        // Android Phone - Screen Touch
        if (Touchscreen.current != null &&
            Touchscreen.current.primaryTouch.press.wasPressedThisFrame)
        {
            touchPosition =
                Touchscreen.current.primaryTouch.position.ReadValue();
        }

        // Unity Editor - Mouse Click
        else if (Mouse.current != null &&
                 Mouse.current.leftButton.wasPressedThisFrame)
        {
            touchPosition = Mouse.current.position.ReadValue();
        }

        else
        {
            return;
        }

        // Check required references
        if (raycastManager == null || cpuPrefab == null)
        {
            Debug.LogWarning("AR references are missing!");
            return;
        }

        // Find a detected AR plane
        if (raycastManager.Raycast(
            touchPosition,
            hits,
            TrackableType.PlaneWithinPolygon))
        {
            Pose hitPose = hits[0].pose;

            // Place CPU only once
            if (placedCPU == null)
            {
                placedCPU = Instantiate(
                    cpuPrefab,
                    hitPose.position,
                    hitPose.rotation
                );

                Debug.Log("CPU Model placed successfully!");
            }
        }
        else
        {
            Debug.Log("No AR plane detected at this position.");
        }
    }
}
