
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using UnityEngine.InputSystem;
using System.Collections.Generic;

public class MotherboardARPlacement : MonoBehaviour
{
    public ARRaycastManager raycastManager;
    public GameObject motherboardPrefab;
    public Camera arCamera;

    public float rotationSpeed = 0.5f;
    public float minScale = 0.3f;
    public float maxScale = 2f;

    private GameObject placedMotherboard;
    private List<ARRaycastHit> hits = new List<ARRaycastHit>();

    private Vector2 previousTouch0;
    private Vector2 previousTouch1;
    private float previousDistance;

    void Update()
    {
        HandlePlacement();

        if (Touchscreen.current != null &&
            Touchscreen.current.touches.Count >= 2)
        {
            HandleRotationAndScale();
        }
    }

    void HandlePlacement()
    {
        Vector2 touchPosition;
        bool tapped = false;

        if (Touchscreen.current != null &&
            Touchscreen.current.primaryTouch.press.wasPressedThisFrame)
        {
            touchPosition =
                Touchscreen.current.primaryTouch.position.ReadValue();
            tapped = true;
        }
        else if (Mouse.current != null &&
                 Mouse.current.leftButton.wasPressedThisFrame)
        {
            touchPosition = Mouse.current.position.ReadValue();
            tapped = true;
        }
        else
        {
            return;
        }

        if (raycastManager == null || motherboardPrefab == null)
        {
            Debug.LogWarning("AR references are missing!");
            return;
        }

        if (raycastManager.Raycast(
            touchPosition, hits, TrackableType.PlaneWithinPolygon))
        {
            Pose hitPose = hits[0].pose;

            if (placedMotherboard == null)
            {
                placedMotherboard = Instantiate(
                    motherboardPrefab,
                    hitPose.position,
                    hitPose.rotation
                );

                Debug.Log("Motherboard placed successfully!");
            }
            else
            {
                placedMotherboard.transform.position = hitPose.position;
                placedMotherboard.transform.rotation = hitPose.rotation;

                Debug.Log("Motherboard repositioned!");
            }
        }
    }

    void HandleRotationAndScale()
    {
        var touches = Touchscreen.current.touches;

        Vector2 touch0 = touches[0].position.ReadValue();
        Vector2 touch1 = touches[1].position.ReadValue();

        if (placedMotherboard == null)
        {
            previousTouch0 = touch0;
            previousTouch1 = touch1;
            previousDistance = Vector2.Distance(touch0, touch1);
            return;
        }

        Vector2 previousDirection = previousTouch1 - previousTouch0;
        Vector2 currentDirection = touch1 - touch0;

        float angle = Vector2.SignedAngle(
            previousDirection, currentDirection);

        placedMotherboard.transform.Rotate(
            Vector3.up, -angle * rotationSpeed, Space.World);

        float currentDistance = Vector2.Distance(touch0, touch1);

        if (previousDistance > 0)
        {
            float scaleFactor = currentDistance / previousDistance;

            Vector3 newScale =
                placedMotherboard.transform.localScale * scaleFactor;

            float clampedScale = Mathf.Clamp(
                newScale.x, minScale, maxScale);

            placedMotherboard.transform.localScale =
                Vector3.one * clampedScale;
        }

        previousTouch0 = touch0;
        previousTouch1 = touch1;
        previousDistance = currentDistance;
    }
}