
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.InputSystem;

public class CPUStepLearningManager : MonoBehaviour
{
    [Header("UI References")]
    public TMP_Text stepNumberText;
    public TMP_Text stepTitleText;
    public TMP_Text stepDescriptionText;
    public TMP_Text codeText;

    [Header("3D Model References")]
    public Transform cpuModel;
    public Camera modelCamera;
    public RawImage modelDisplay;
    public RenderTexture renderTexture;

    [Header("Model Interaction")]
    public float rotationSpeed = 0.35f;
    public float zoomSpeed = 0.002f;

    private Transform internalRoot;
    private Transform controlUnit;
    private Transform alu;

    private int currentStep = 0;

    private float initialZoom;
    private float minZoom;
    private float maxZoom;

    private Vector2 previousTouchPosition;
    private float previousPinchDistance;

    private string[] stepTitles =
    {
        "FETCH – Get Instruction",
        "DECODE – Understand Instruction",
        "EXECUTE – Perform Operation"
    };

    private string[] stepDescriptions =
    {
        "The CPU fetches the next instruction from main memory.",
        "The Control Unit decodes and understands the instruction.",
        "The ALU executes the instruction and produces a result."
    };

    private string[] codeLines =
    {
        "LOAD R1, [MEMORY]",
        "DECODE R1",
        "EXECUTE R1"
    };

    void Start()
    {
        FindInternalComponents();
        SetupInternalComponents();
        SetupCPUModel();
        ShowStep();
    }

    Transform FindChildByName(string objectName)
    {
        Transform[] all =
            cpuModel.GetComponentsInChildren<Transform>(true);

        foreach (Transform item in all)
        {
            if (item.name == objectName)
                return item;
        }

        return null;
    }

    void FindInternalComponents()
    {
        if (cpuModel == null)
            return;

        internalRoot =
            FindChildByName("CPUInternalComponents");

        if (internalRoot == null)
        {
            Debug.LogError("CPUInternalComponents not found!");
            return;
        }

        controlUnit =
            FindChildByName("ControlUnit3D");

        alu =
            FindChildByName("ALU3D");

        if (controlUnit == null || alu == null)
        {
            Debug.LogError("CU or ALU object not found!");
        }
    }

    void SetupInternalComponents()
    {
        if (internalRoot == null ||
            controlUnit == null || alu == null)
            return;

        Renderer[] renderers =
            cpuModel.GetComponentsInChildren<Renderer>(true);

        Bounds bounds = new Bounds();
        bool hasBounds = false;

        foreach (Renderer r in renderers)
        {
            if (r.transform == internalRoot ||
                r.transform.IsChildOf(internalRoot))
                continue;

            if (!hasBounds)
            {
                bounds = r.bounds;
                hasBounds = true;
            }
            else
            {
                bounds.Encapsulate(r.bounds);
            }
        }

        if (!hasBounds)
            return;

        Vector3 localCenter =
            cpuModel.InverseTransformPoint(bounds.center);

        Vector3 localSize =
            new Vector3(
                bounds.size.x /
                    Mathf.Max(Mathf.Abs(cpuModel.lossyScale.x), 0.001f),
                bounds.size.y /
                    Mathf.Max(Mathf.Abs(cpuModel.lossyScale.y), 0.001f),
                bounds.size.z /
                    Mathf.Max(Mathf.Abs(cpuModel.lossyScale.z), 0.001f)
            );

        float width = localSize.x;
        float height = localSize.y;
        float depth = localSize.z;

        // Larger CU and ALU blocks
        float blockWidth = width * 0.24f;

        float blockHeight =
            Mathf.Max(height * 0.50f, width * 0.09f);

        float blockDepth =
            Mathf.Max(depth * 0.12f, width * 0.025f);

        Vector3 blockScale =
            new Vector3(blockWidth, blockHeight, blockDepth);

        controlUnit.localScale = blockScale;
        alu.localScale = blockScale;

        // Keep a visible gap between CPU and both blocks
        float gap = width * 0.08f;

        float sideDistance =
            width * 0.5f + gap + blockWidth * 0.5f;

        // Move blocks slightly upward to compensate
        // for the angled camera's visual projection.
        float verticalOffset = depth * 0.25f;

        float frontZ =
            localCenter.z - depth * 0.5f - blockDepth * 0.15f;

        Vector3 leftPosition =
            new Vector3(
                localCenter.x - sideDistance,
                localCenter.y + verticalOffset,
                frontZ
            );

        Vector3 rightPosition =
            new Vector3(
                localCenter.x + sideDistance,
                localCenter.y + verticalOffset,
                frontZ
            );

        controlUnit.localPosition =
            internalRoot.InverseTransformPoint(
                cpuModel.TransformPoint(leftPosition)
            );

        alu.localPosition =
            internalRoot.InverseTransformPoint(
                cpuModel.TransformPoint(rightPosition)
            );

        controlUnit.localRotation = Quaternion.identity;
        alu.localRotation = Quaternion.identity;

        Debug.Log("CU LEFT and ALU RIGHT setup complete.");
    }

    void SetupCPUModel()
    {
        if (cpuModel == null || modelCamera == null ||
            modelDisplay == null || renderTexture == null)
        {
            Debug.LogError("CPU Model references are missing!");
            return;
        }

        Renderer[] renderers =
            cpuModel.GetComponentsInChildren<Renderer>(true);

        Bounds bounds = new Bounds();
        bool hasBounds = false;

        foreach (Renderer r in renderers)
        {
            if (internalRoot != null &&
                (r.transform == internalRoot ||
                 r.transform.IsChildOf(internalRoot)))
                continue;

            if (!hasBounds)
            {
                bounds = r.bounds;
                hasBounds = true;
            }
            else
            {
                bounds.Encapsulate(r.bounds);
            }
        }

        if (!hasBounds)
        {
            Debug.LogError("CPU renderers not found!");
            return;
        }

        Vector3 center = bounds.center;

        modelCamera.targetTexture = renderTexture;
        modelDisplay.texture = renderTexture;

        modelCamera.orthographic = true;

        float aspect =
            (float)renderTexture.width / renderTexture.height;

        // Match camera framing to the larger blocks
        float blockWidth = bounds.size.x * 0.24f;
        float gap = bounds.size.x * 0.08f;

        float totalHalfWidth =
            bounds.extents.x + gap + blockWidth * 0.5f;

        float blockHalfHeight =
            Mathf.Max(
                bounds.size.y * 0.50f,
                bounds.size.x * 0.09f
            ) * 0.5f;

        initialZoom = Mathf.Max(
            bounds.extents.y,
            blockHalfHeight,
            totalHalfWidth / aspect
        ) * 1.25f;

        initialZoom = Mathf.Max(initialZoom, 0.05f);

        minZoom = initialZoom * 0.35f;
        maxZoom = initialZoom * 3.5f;

        modelCamera.orthographicSize = initialZoom;

        float cameraDistance =
            Mathf.Max(10f, bounds.extents.magnitude * 3f);

        // Keep the existing angled camera
        Vector3 cameraDirection =
            new Vector3(0f, 0.55f, -1f).normalized;

        modelCamera.transform.position =
            center + cameraDirection * cameraDistance;

        modelCamera.transform.LookAt(center);

        modelCamera.nearClipPlane = 0.01f;
        modelCamera.farClipPlane = cameraDistance * 5f;
        modelCamera.cullingMask = -1;

        Debug.Log("Angled CPU Camera Setup Complete!");
    }

    void Update()
    {
        HandleMouseInput();
        HandleTouchInput();
    }

    void HandleMouseInput()
    {
        if (Mouse.current == null || modelDisplay == null)
            return;

        Vector2 mousePosition =
            Mouse.current.position.ReadValue();

        if (!IsPointerOverModelDisplay(mousePosition))
            return;

        if (Mouse.current.leftButton.isPressed)
        {
            Vector2 delta =
                Mouse.current.delta.ReadValue();

            RotateModel(delta);
        }

        float scroll =
            Mouse.current.scroll.ReadValue().y;

        if (Mathf.Abs(scroll) > 0.01f)
        {
            float scrollAmount =
                Mathf.Abs(scroll) > 10f
                ? scroll / 120f
                : scroll;

            ZoomModel(scrollAmount * 0.18f);
        }
    }

    void HandleTouchInput()
    {
        if (Touchscreen.current == null || modelDisplay == null)
            return;

        var touches = Touchscreen.current.touches;

        if (touches.Count >= 2 &&
            touches[0].press.isPressed &&
            touches[1].press.isPressed)
        {
            Vector2 first =
                touches[0].position.ReadValue();

            Vector2 second =
                touches[1].position.ReadValue();

            if (!IsPointerOverModelDisplay(first) ||
                !IsPointerOverModelDisplay(second))
            {
                previousPinchDistance = 0;
                return;
            }

            float distance =
                Vector2.Distance(first, second);

            if (previousPinchDistance > 0)
            {
                float difference =
                    distance - previousPinchDistance;

                ZoomModel(difference * zoomSpeed);
            }

            previousPinchDistance = distance;
            return;
        }

        previousPinchDistance = 0;

        var touch = Touchscreen.current.primaryTouch;

        if (touch.press.wasPressedThisFrame)
        {
            previousTouchPosition =
                touch.position.ReadValue();
        }

        if (touch.press.isPressed)
        {
            Vector2 currentPosition =
                touch.position.ReadValue();

            if (!IsPointerOverModelDisplay(currentPosition))
                return;

            Vector2 delta =
                currentPosition - previousTouchPosition;

            RotateModel(delta);

            previousTouchPosition = currentPosition;
        }
    }

    bool IsPointerOverModelDisplay(Vector2 screenPosition)
    {
        if (modelDisplay == null)
            return false;

        Canvas canvas = modelDisplay.canvas;
        Camera eventCamera = null;

        if (canvas != null &&
            canvas.renderMode != RenderMode.ScreenSpaceOverlay)
        {
            eventCamera = canvas.worldCamera;
        }

        return RectTransformUtility.RectangleContainsScreenPoint(
            modelDisplay.rectTransform,
            screenPosition,
            eventCamera
        );
    }

    void RotateModel(Vector2 delta)
    {
        if (cpuModel == null || modelCamera == null)
            return;

        cpuModel.Rotate(
            Vector3.up,
            -delta.x * rotationSpeed,
            Space.World
        );

        cpuModel.Rotate(
            modelCamera.transform.right,
            delta.y * rotationSpeed,
            Space.World
        );
    }

    void ZoomModel(float amount)
    {
        if (modelCamera == null)
            return;

        float newSize =
            modelCamera.orthographicSize *
            Mathf.Exp(-amount);

        modelCamera.orthographicSize =
            Mathf.Clamp(newSize, minZoom, maxZoom);
    }

    public void NextStep()
    {
        if (currentStep < 2)
        {
            currentStep++;
            ShowStep();
        }
    }

    public void PreviousStep()
    {
        if (currentStep > 0)
        {
            currentStep--;
            ShowStep();
        }
    }

    void ShowStep()
    {
        stepNumberText.text =
            "STEP " + (currentStep + 1) + " / 03";

        stepTitleText.text =
            stepTitles[currentStep];

        stepDescriptionText.text =
            stepDescriptions[currentStep];

        string display = "";

        for (int i = 0; i < codeLines.Length; i++)
        {
            if (i == currentStep)
            {
                display += "<color=#49E6F7><b>" +
                    codeLines[i] + "</b></color>\n";
            }
            else
            {
                display += "<color=#FFFFFF>" +
                    codeLines[i] + "</color>\n";
            }
        }

        codeText.text = display;
    }
}
