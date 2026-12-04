
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

public class CPUARPlacement : MonoBehaviour
{
    [Header("AR References")]
    public ARRaycastManager raycastManager;
    public GameObject cpuPrefab;
    public Camera arCamera;

    [Header("Model Settings")]
    public float rotationSpeed = 1f;
    public float minScale = 0.3f;
    public float maxScale = 2f;

    private GameObject placedCPU;

    private static readonly List<ARRaycastHit> hits =
        new List<ARRaycastHit>();

    private float previousTouchDistance;

    void Update()
    {
        if (placedCPU == null)
        {
            HandlePlacement();
        }
        else
        {
            HandleRotationAndScale();
            HandleReposition();
        }
    }

    void HandlePlacement()
    {
        Vector2 position;

        if (TryGetTapPosition(out position))
        {
            PlaceCPU(position);
        }
    }

    bool TryGetTapPosition(out Vector2 position)
    {
        position = Vector2.zero;

        if (Touchscreen.current != null &&
            Touchscreen.current.primaryTouch.press.wasPressedThisFrame)
        {
            position = Touchscreen.current.primaryTouch.position.ReadValue();
            return true;
        }

        if (Mouse.current != null &&
            Mouse.current.leftButton.wasPressedThisFrame)
        {
            position = Mouse.current.position.ReadValue();
            return true;
        }

        return false;
    }

    void PlaceCPU(Vector2 position)
    {
        if (raycastManager == null || cpuPrefab == null)
        {
            Debug.LogWarning("AR references are missing!");
            return;
        }

        if (raycastManager.Raycast(
            position,
            hits,
            TrackableType.PlaneWithinPolygon))
        {
            Pose hitPose = hits[0].pose;

            placedCPU = Instantiate(
                cpuPrefab,
                hitPose.position,
                hitPose.rotation
            );

            Debug.Log("CPU Model placed successfully!");
        }
        else
        {
            Debug.Log("No AR plane detected.");
        }
    }

    void HandleRotationAndScale()
    {
        if (Touchscreen.current == null)
            return;

        var touches = Touchscreen.current.touches;

        if (touches.Count < 2)
            return;

        var touch1 = touches[0];
        var touch2 = touches[1];

        if (!touch1.press.isPressed || !touch2.press.isPressed)
        {
            previousTouchDistance = 0;
            return;
        }

        Vector2 pos1 = touch1.position.ReadValue();
        Vector2 pos2 = touch2.position.ReadValue();

        float currentDistance = Vector2.Distance(pos1, pos2);

        if (previousTouchDistance > 0)
        {
            float difference = currentDistance - previousTouchDistance;

            Vector3 newScale = placedCPU.transform.localScale +
                Vector3.one * (difference * 0.001f);

            float scaleValue = Mathf.Clamp(
                newScale.x,
                minScale,
                maxScale
            );

            placedCPU.transform.localScale =
                Vector3.one * scaleValue;

            float rotation = Vector2.SignedAngle(
                touch1.delta.ReadValue(),
                touch2.delta.ReadValue()
            );

            placedCPU.transform.Rotate(
                Vector3.up,
                rotation * rotationSpeed,
                Space.World
            );
        }

        previousTouchDistance = currentDistance;
    }

    void HandleReposition()
    {
        Vector2 position;

        if (TryGetTapPosition(out position))
        {
            if (raycastManager != null &&
                raycastManager.Raycast(
                    position,
                    hits,
                    TrackableType.PlaneWithinPolygon))
            {
                Pose hitPose = hits[0].pose;

                placedCPU.transform.position = hitPose.position;
                Debug.Log("CPU Model repositioned!");
            }
        }
    }
}
