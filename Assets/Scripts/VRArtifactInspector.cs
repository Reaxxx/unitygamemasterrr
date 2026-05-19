using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.InputSystem;
using System.Collections;

[RequireComponent(typeof(XRGrabInteractable))]
[RequireComponent(typeof(Rigidbody))]
public class VRArtifactInspector : MonoBehaviour
{
    [Header("Examine Settings")]
    public float inspectionDistance = 0.5f;
    public float minDistance = 0.3f;
    public float maxDistance = 0.8f;
    public float rotationSpeed = 150f;
    public float transitionDuration = 1.0f;

    [Header("Popup Settings")]
    public GameObject popupPrefab;
    public string artifactTitle;
    [TextArea] public string artifactDescription;
    public float popupGap = 0.15f;

    [Header("Input Actions")]
    public InputActionProperty leftThumbstick;
    public InputActionProperty rightThumbstick;

    private XRGrabInteractable grabInteractable;
    private Rigidbody rb;
    
    private Vector3 originalPos;
    private Quaternion originalRot;
    private Vector3 originalScale;
    private Transform originalParent;
    private bool originalKinematic;
    private bool originalGravity;

    private bool isInspecting = false;
    private Transform cameraTransform;
    private float currentDistance;
    private float currentPitch = 0;
    private float currentYaw = 0;
    private Coroutine transitionCoroutine;

    private GameObject spawnedPopup;
    private ArtifactPopup popupScript;
    private Collider artifactCollider;

    private void Awake()
    {
        grabInteractable = GetComponent<XRGrabInteractable>();
        rb = GetComponent<Rigidbody>();
        artifactCollider = GetComponent<Collider>();
        
        if (Camera.main != null)
            cameraTransform = Camera.main.transform;

        originalParent = transform.parent;
        originalPos = transform.position;
        originalRot = transform.rotation;
        originalScale = transform.localScale;
        originalKinematic = rb.isKinematic;
        originalGravity = rb.useGravity;

        // XRI Setup
        grabInteractable.movementType = XRBaseInteractable.MovementType.Instantaneous;
        grabInteractable.throwOnDetach = false;
        grabInteractable.trackRotation = false;
        grabInteractable.trackPosition = false;
        grabInteractable.retainTransformParent = false;
    }

    private void OnEnable()
    {
        grabInteractable.selectEntered.AddListener(OnGrab);
        grabInteractable.selectExited.AddListener(OnRelease);
    }

    private void OnDisable()
    {
        grabInteractable.selectEntered.RemoveListener(OnGrab);
        grabInteractable.selectExited.RemoveListener(OnRelease);
        
        if (leftThumbstick.action != null) leftThumbstick.action.Disable();
        if (rightThumbstick.action != null) rightThumbstick.action.Disable();

        if (spawnedPopup != null) Destroy(spawnedPopup);
    }

    private void OnGrab(SelectEnterEventArgs args)
    {
        if (cameraTransform == null && Camera.main != null)
            cameraTransform = Camera.main.transform;

        StopCurrentTransition();
        isInspecting = true;
        currentDistance = inspectionDistance;
        currentYaw = 0;
        currentPitch = 0;

        if (!rb.isKinematic)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }
        rb.isKinematic = true;
        rb.useGravity = false;

        transform.SetParent(null, true);

        if (leftThumbstick.action != null) leftThumbstick.action.Enable();
        if (rightThumbstick.action != null) rightThumbstick.action.Enable();

        if (popupPrefab != null)
        {
            spawnedPopup = Instantiate(popupPrefab);
            popupScript = spawnedPopup.GetComponent<ArtifactPopup>();
            if (popupScript != null)
            {
                string title = string.IsNullOrEmpty(artifactTitle) ? name.Replace("Meshy_AI_", "").Replace("_texture", "").Replace("_", " ") : artifactTitle;
                Debug.Log($"[VRArtifactInspector] Spawning popup for {name} with title: {title}");
                popupScript.SetContent(title, artifactDescription);
                popupScript.SetAlpha(0);
            }
            else
            {
                Debug.LogError("[VRArtifactInspector] Popup prefab is missing ArtifactPopup script!");
            }
        }

        transitionCoroutine = StartCoroutine(TransitionToInspection());
    }

    private void OnRelease(SelectExitEventArgs args)
    {
        isInspecting = false;
        StopCurrentTransition();

        if (leftThumbstick.action != null) leftThumbstick.action.Disable();
        if (rightThumbstick.action != null) rightThumbstick.action.Disable();

        if (spawnedPopup != null) Destroy(spawnedPopup);

        transitionCoroutine = StartCoroutine(TransitionToOriginal());
    }

    private void Update()
    {
        if (isInspecting && transitionCoroutine == null)
        {
            HandleInput();
            UpdateInspectionTransform();
            UpdatePopupTransform();
        }
        else if (isInspecting && transitionCoroutine != null)
        {
             UpdatePopupTransform();
        }
    }

    private void UpdatePopupTransform()
    {
        if (spawnedPopup == null || cameraTransform == null) return;

        // 1. Calculate target scale based on artifact bounds (High-Res Popup)
        // Canvas width is 1200 units. We want physical width ~0.5m average.
        // Base scale 0.0005 makes 1200 units = 0.6 meters.
        float artifactSize = 0.5f;
        if (artifactCollider != null)
        {
            artifactSize = artifactCollider.bounds.size.magnitude;
        }
        
        float targetBaseScale = (artifactSize * 0.8f) / 1200f; // Scale factor to match artifact size
        targetBaseScale = Mathf.Clamp(targetBaseScale, 0.0002f, 0.0006f); // Clamp for VR readability
        
        spawnedPopup.transform.localScale = Vector3.Lerp(spawnedPopup.transform.localScale, Vector3.one * targetBaseScale, Time.deltaTime * 5f);

        // 2. Calculate position (always RIGHT relative to player camera)
        float popupPhysicalWidth = 1200f * spawnedPopup.transform.localScale.x;
        float artifactRadius = (artifactCollider != null) ? artifactCollider.bounds.extents.x : 0.2f;
        float horizontalOffset = artifactRadius + (popupPhysicalWidth * 0.5f) + popupGap;
        
        Vector3 targetPos = transform.position + cameraTransform.right * horizontalOffset;
        
        // Ensure it doesn't clip through the artifact by adding a slight forward offset if needed
        // but the prompt says "always RIGHT side... never behind... never inside"
        spawnedPopup.transform.position = Vector3.Lerp(spawnedPopup.transform.position, targetPos, Time.deltaTime * 10f);
        
        // 3. Billboard rotation (face player)
        // Correct billboard: popup front should face camera.
        // In uGUI World Space, front is looking at the plane. 
        // We use LookRotation to point the popup's forward away from the camera, 
        // which makes the front (XY plane) face the camera.
        Vector3 forward = spawnedPopup.transform.position - cameraTransform.position;
        if (forward != Vector3.zero)
        {
            spawnedPopup.transform.rotation = Quaternion.LookRotation(forward);
        }
        
        // 4. Fade in
        if (popupScript != null && popupScript.canvasGroup != null)
        {
            popupScript.canvasGroup.alpha = Mathf.MoveTowards(popupScript.canvasGroup.alpha, 1f, Time.deltaTime * 2f);
        }
    }

    private void HandleInput()
    {
        if (cameraTransform == null) return;

        // Rotation (Right Stick)
        Vector2 rotInput = rightThumbstick.action != null ? rightThumbstick.action.ReadValue<Vector2>() : Vector2.zero;
        currentYaw -= rotInput.x * rotationSpeed * Time.deltaTime;
        currentPitch += rotInput.y * rotationSpeed * 0.5f * Time.deltaTime;
        currentPitch = Mathf.Clamp(currentPitch, -80f, 80f);

        // Zoom (Left Stick Vertical)
        Vector2 zoomInput = leftThumbstick.action != null ? leftThumbstick.action.ReadValue<Vector2>() : Vector2.zero;
        currentDistance += zoomInput.y * Time.deltaTime * 0.5f;
        currentDistance = Mathf.Clamp(currentDistance, minDistance, maxDistance);

        Quaternion targetRot = Quaternion.AngleAxis(currentYaw, cameraTransform.up) * 
                               Quaternion.AngleAxis(currentPitch, cameraTransform.right) * 
                               originalRot;
        
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, Time.deltaTime * 10f);
    }

    private void UpdateInspectionTransform()
    {
        if (cameraTransform == null) return;
        Vector3 targetPos = cameraTransform.position + cameraTransform.forward * currentDistance;
        transform.position = Vector3.Lerp(transform.position, targetPos, Time.deltaTime * 15f);
    }

    private IEnumerator TransitionToInspection()
    {
        float elapsed = 0;
        Vector3 startPos = transform.position;
        while (elapsed < transitionDuration)
        {
            if (cameraTransform == null) break;
            elapsed += Time.deltaTime;
            float t = elapsed / transitionDuration;
            float ease = 1 - Mathf.Pow(1 - t, 3);
            Vector3 targetPos = cameraTransform.position + cameraTransform.forward * currentDistance;
            transform.position = Vector3.Lerp(startPos, targetPos, ease);
            yield return null;
        }
        transitionCoroutine = null;
    }

    private IEnumerator TransitionToOriginal()
    {
        float elapsed = 0;
        Vector3 startPos = transform.position;
        Quaternion startRot = transform.rotation;
        while (elapsed < transitionDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / transitionDuration;
            float ease = t < 0.5 ? 4 * t * t * t : 1 - Mathf.Pow(-2 * t + 2, 3) / 2;
            transform.position = Vector3.Lerp(startPos, originalPos, ease);
            transform.rotation = Quaternion.Slerp(startRot, originalRot, ease);
            yield return null;
        }
        transform.SetParent(originalParent, true);
        transform.position = originalPos;
        transform.rotation = originalRot;
        rb.isKinematic = originalKinematic;
        rb.useGravity = originalGravity;
        transitionCoroutine = null;
    }

    private void StopCurrentTransition()
    {
        if (transitionCoroutine != null)
        {
            StopCoroutine(transitionCoroutine);
            transitionCoroutine = null;
        }
    }
}

