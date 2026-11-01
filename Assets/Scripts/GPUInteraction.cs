
using UnityEngine;
using UnityEngine.EventSystems;

public class GPUInteraction : MonoBehaviour
{
    public float rotationSpeed = 0.3f;
    public float zoomAmount = 0.15f;
    public float minScale = 0.5f;
    public float maxScale = 1.8f;

    private GPURotation autoRotation;
    private bool isDragging = false;
    private Vector2 lastPointerPosition;

    void Start()
    {
        autoRotation = GetComponent<GPURotation>();

        // Start with automatic rotation disabled
        if (autoRotation != null)
            autoRotation.enabled = false;
    }

    void Update()
    {
        // Phone touch rotation
        if (Input.touchCount > 0)
        {
            Touch touch = Input.GetTouch(0);

            if (touch.phase == TouchPhase.Began)
            {
                isDragging =
                    EventSystem.current == null ||
                    !EventSystem.current.IsPointerOverGameObject(
                        touch.fingerId);

                lastPointerPosition = touch.position;
            }
            else if (touch.phase == TouchPhase.Moved &&
                     isDragging)
            {
                RotateModel(touch.position);
            }
            else if (touch.phase == TouchPhase.Ended ||
                     touch.phase == TouchPhase.Canceled)
            {
                isDragging = false;
            }

            return;
        }

        // Mouse rotation in Unity Editor
        if (Input.GetMouseButtonDown(0))
        {
            isDragging =
                EventSystem.current == null ||
                !EventSystem.current.IsPointerOverGameObject();

            lastPointerPosition = Input.mousePosition;
        }

        if (Input.GetMouseButton(0) && isDragging)
        {
            RotateModel(Input.mousePosition);
        }

        if (Input.GetMouseButtonUp(0))
        {
            isDragging = false;
        }
    }

    void RotateModel(Vector2 currentPosition)
    {
        Vector2 delta =
            currentPosition - lastPointerPosition;

        transform.Rotate(
            Vector3.up,
            -delta.x * rotationSpeed,
            Space.World
        );

        transform.Rotate(
            Vector3.right,
            delta.y * rotationSpeed,
            Space.World
        );

        lastPointerPosition = currentPosition;
    }

    public void ZoomIn()
    {
        ChangeScale(zoomAmount);
    }

    public void ZoomOut()
    {
        ChangeScale(-zoomAmount);
    }

    void ChangeScale(float amount)
    {
        float newScale = Mathf.Clamp(
            transform.localScale.x + amount,
            minScale,
            maxScale
        );

        transform.localScale =
            Vector3.one * newScale;
    }

    public void ToggleAutoRotation()
    {
        if (autoRotation != null)
            autoRotation.enabled = !autoRotation.enabled;
    }
}
