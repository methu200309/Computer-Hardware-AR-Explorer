
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using UnityEngine.InputSystem;

public class GPUARPlacement : MonoBehaviour
{
    [Header("AR References")]
    public ARRaycastManager raycastManager;
    public GameObject gpuPrefab;
    public Camera arCamera;

    [Header("Model Settings")]
    public float rotationSpeed = 1f;
    public float minScale = 0.3f;
    public float maxScale = 2f;

    private GameObject placedGPU;

    private static readonly List<ARRaycastHit> hits =
        new List<ARRaycastHit>();

    private float previousTouchDistance;

    void Update()
    {
        if (placedGPU == null)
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
            PlaceGPU(position);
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

    void PlaceGPU(Vector2 position)
    {
        if (raycastManager == null || gpuPrefab == null)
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

            placedGPU = Instantiate(
                gpuPrefab,
                hitPose.position,
                hitPose.rotation
            );

            Debug.Log("GPU Model placed successfully!");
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

            float scaleValue = Mathf.Clamp(
                placedGPU.transform.localScale.x + difference * 0.001f,
                minScale,
                maxScale
            );

            placedGPU.transform.localScale =
                Vector3.one * scaleValue;

            float rotation = Vector2.SignedAngle(
                touch1.delta.ReadValue(),
                touch2.delta.ReadValue()
            );

            placedGPU.transform.Rotate(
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

                placedGPU.transform.position = hitPose.position;
                Debug.Log("GPU Model repositioned!");
            }
        }
    }
}
