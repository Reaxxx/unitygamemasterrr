using UnityEngine;
using UnityEditor;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.InputSystem;
using System.Collections.Generic;
using System.Linq;

public class InventionSetupTool
{
    [MenuItem("Tools/Museum System/Standardize All Artifacts (No Popups)")]
    public static void ApplyMuseumSystem()
    {
        var allMeshy = Object.FindObjectsByType<GameObject>(FindObjectsInactive.Include, FindObjectsSortMode.None)
            .Where(o => o.name.StartsWith("Meshy_AI", System.StringComparison.OrdinalIgnoreCase)).ToList();

        foreach (var obj in allMeshy)
        {
            Undo.RecordObject(obj, "Museum Standardization");
            
            // 1. Component Cleanup
            CleanComponents(obj);

            // 2. Physics & Collider
            SetupPhysics(obj);

            // 3. Interaction
            var grab = obj.GetComponent<XRGrabInteractable>();
            if (grab == null) grab = obj.AddComponent<XRGrabInteractable>();
            grab.movementType = XRBaseInteractable.MovementType.Instantaneous;
            grab.throwOnDetach = false;
            grab.retainTransformParent = false;

            // 4. Inspector Logic
            var inspector = obj.GetComponent<VRArtifactInspector>();
            if (inspector == null) inspector = obj.AddComponent<VRArtifactInspector>();
            
            // 5. Input Wiring
            WireInputs(inspector);

            EditorUtility.SetDirty(obj);
        }

        Debug.Log($"Standardized {allMeshy.Count} artifacts (Interaction Only).");
    }

    private static void SetupPhysics(GameObject obj)
    {
        var rb = obj.GetComponent<Rigidbody>();
        if (rb == null) rb = obj.AddComponent<Rigidbody>();
        rb.isKinematic = true; 
        rb.useGravity = false;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        rb.collisionDetectionMode = CollisionDetectionMode.Continuous;

        var col = obj.GetComponent<BoxCollider>();
        if (col == null) 
        {
            var existingCol = obj.GetComponent<Collider>();
            if (existingCol != null && !(existingCol is BoxCollider)) Undo.DestroyObjectImmediate(existingCol);
            col = obj.AddComponent<BoxCollider>();
        }
        
        var meshRenderer = obj.GetComponentInChildren<MeshRenderer>();
        if (meshRenderer != null)
        {
            Vector3 worldSize = meshRenderer.bounds.size;
            Vector3 lossyScale = obj.transform.lossyScale;
            col.size = new Vector3(
                lossyScale.x != 0 ? worldSize.x / lossyScale.x : 1, 
                lossyScale.y != 0 ? worldSize.y / lossyScale.y : 1, 
                lossyScale.z != 0 ? worldSize.z / lossyScale.z : 1
            );
            col.center = obj.transform.InverseTransformPoint(meshRenderer.bounds.center);
        }
    }

    private static void CleanComponents(GameObject obj)
    {
        var components = obj.GetComponents<Component>();
        var allowed = new HashSet<System.Type> {
            typeof(Transform), typeof(MeshFilter), typeof(MeshRenderer),
            typeof(Rigidbody), typeof(BoxCollider), typeof(XRGrabInteractable),
            typeof(VRArtifactInspector)
        };

        for (int i = components.Length - 1; i >= 0; i--)
        {
            if (components[i] == null) continue;
            var type = components[i].GetType();
            if (!allowed.Contains(type))
            {
                // Remove the old inspector, popup info, or other leftover UI scripts
                string typeName = type.Name;
                if (typeName == "VRInventionInspector" || typeName == "MuseumArtifactInfo" || typeName == "InventionInfo")
                {
                    Undo.DestroyObjectImmediate(components[i]);
                }
            }
        }
    }

    private static void WireInputs(VRArtifactInspector inspector)
    {
        string[] guids = AssetDatabase.FindAssets("XRI Default Input Actions t:InputActionAsset");
        if (guids.Length > 0)
        {
            var asset = AssetDatabase.LoadAssetAtPath<InputActionAsset>(AssetDatabase.GUIDToAssetPath(guids[0]));
            var leftThumb = asset.FindAction("XRI Left/Thumbstick");
            var rightThumb = asset.FindAction("XRI Right/Thumbstick");
            
            if (leftThumb != null) inspector.leftThumbstick = new InputActionProperty(leftThumb);
            if (rightThumb != null) inspector.rightThumbstick = new InputActionProperty(rightThumb);
        }
    }
}



