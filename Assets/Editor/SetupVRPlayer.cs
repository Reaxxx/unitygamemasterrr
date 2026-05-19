using UnityEditor;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Inputs;
using UnityEngine.InputSystem;

public class SetupVRPlayer
{
    public static void Execute()
    {
        // 1. Create XR Origin (VR)
        EditorApplication.ExecuteMenuItem("GameObject/XR/XR Origin (VR)");
        
        var xrOriginGo = GameObject.Find("XR Origin (XR Rig)");
        if (xrOriginGo == null) xrOriginGo = GameObject.Find("XR Origin");
        
        if (xrOriginGo != null)
        {
            xrOriginGo.name = "XR Player";
            
            // 2. Add Locomotion System if not present
            var locomotionSystem = xrOriginGo.GetComponent<LocomotionSystem>();
            if (locomotionSystem == null)
            {
                locomotionSystem = xrOriginGo.AddComponent<LocomotionSystem>();
                locomotionSystem.xrOrigin = xrOriginGo.GetComponent<Unity.XR.CoreUtils.XROrigin>();
            }

            // 3. Add Teleportation Provider
            var teleportationProvider = xrOriginGo.GetComponent<UnityEngine.XR.Interaction.Toolkit.Locomotion.Teleportation.TeleportationProvider>();
            if (teleportationProvider == null)
            {
                teleportationProvider = xrOriginGo.AddComponent<UnityEngine.XR.Interaction.Toolkit.Locomotion.Teleportation.TeleportationProvider>();
                teleportationProvider.system = locomotionSystem;
            }

            // 4. Add Continuous Move Provider
            var moveProvider = xrOriginGo.GetComponent<ActionBasedContinuousMoveProvider>();
            if (moveProvider == null)
            {
                moveProvider = xrOriginGo.AddComponent<ActionBasedContinuousMoveProvider>();
                moveProvider.system = locomotionSystem;
            }

            // 5. Add Continuous Turn Provider
            var turnProvider = xrOriginGo.GetComponent<ActionBasedContinuousTurnProvider>();
            if (turnProvider == null)
            {
                turnProvider = xrOriginGo.AddComponent<ActionBasedContinuousTurnProvider>();
                turnProvider.system = locomotionSystem;
            }

            // 6. Add Character Controller
            var characterController = xrOriginGo.GetComponent<CharacterController>();
            if (characterController == null)
            {
                characterController = xrOriginGo.AddComponent<CharacterController>();
                characterController.center = new Vector3(0, 1, 0);
                characterController.radius = 0.2f;
                characterController.height = 2f;
            }

            // 7. Assign Input Actions
            var guids = AssetDatabase.FindAssets("XRI Default Input Actions t:InputActionAsset");
            if (guids.Length > 0)
            {
                var path = AssetDatabase.GUIDToAssetPath(guids[0]);
                var asset = AssetDatabase.LoadAssetAtPath<InputActionAsset>(path);
                if (asset != null)
                {
                    if (moveProvider != null)
                    {
                        var moveActionLeft = asset.FindAction("XRI LeftHand Locomotion/Move");
                        if (moveActionLeft != null) moveProvider.leftHandMoveAction = new InputActionProperty(moveActionLeft);
                        
                        var moveActionRight = asset.FindAction("XRI RightHand Locomotion/Move");
                        if (moveActionRight != null) moveProvider.rightHandMoveAction = new InputActionProperty(moveActionRight);
                    }

                    if (turnProvider != null)
                    {
                        var turnActionLeft = asset.FindAction("XRI LeftHand Locomotion/Turn");
                        if (turnActionLeft != null) turnProvider.leftHandTurnAction = new InputActionProperty(turnActionLeft);
                        
                        var turnActionRight = asset.FindAction("XRI RightHand Locomotion/Turn");
                        if (turnActionRight != null) turnProvider.rightHandTurnAction = new InputActionProperty(turnActionRight);
                    }
                }
            }
        }

        // 8. Add Input Action Manager
        var inputManagerGo = new GameObject("Input Action Manager");
        inputManagerGo.transform.SetParent(xrOriginGo != null ? xrOriginGo.transform : null);
        var inputManager = inputManagerGo.AddComponent<InputActionManager>();
        
        var actionGuids = AssetDatabase.FindAssets("XRI Default Input Actions t:InputActionAsset");
        if (actionGuids.Length > 0)
        {
            var path = AssetDatabase.GUIDToAssetPath(actionGuids[0]);
            var asset = AssetDatabase.LoadAssetAtPath<InputActionAsset>(path);
            if (asset != null)
            {
                inputManager.actionAssets = new System.Collections.Generic.List<InputActionAsset> { asset };
            }
        }

        // 9. Make Floor Teleportable
        var floor = GameObject.Find("Environment_VR_Optimized/Floor_Ottoman_Elegant");
        if (floor != null)
        {
            var teleportArea = floor.GetComponent<UnityEngine.XR.Interaction.Toolkit.Locomotion.Teleportation.TeleportationArea>();
            if (teleportArea == null)
            {
                teleportArea = floor.AddComponent<UnityEngine.XR.Interaction.Toolkit.Locomotion.Teleportation.TeleportationArea>();
            }
            
            var collider = floor.GetComponent<Collider>();
            if (collider == null)
            {
                floor.AddComponent<MeshCollider>();
            }
        }
        
        // 10. Add XR Interaction Manager if not present
        if (Object.FindObjectOfType<XRInteractionManager>() == null)
        {
            var interactionManagerGo = new GameObject("XR Interaction Manager");
            interactionManagerGo.AddComponent<XRInteractionManager>();
        }
        
        // 11. Add EventSystem if not present
        if (Object.FindObjectOfType<UnityEngine.EventSystems.EventSystem>() == null)
        {
            EditorApplication.ExecuteMenuItem("GameObject/UI/Event System");
            var eventSystem = Object.FindObjectOfType<UnityEngine.EventSystems.EventSystem>();
            if (eventSystem != null)
            {
                var inputModule = eventSystem.GetComponent<UnityEngine.EventSystems.BaseInputModule>();
                if (inputModule != null) Object.DestroyImmediate(inputModule);
                eventSystem.gameObject.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
            }
        }
    }
}