using UnityEditor;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Inputs;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.InputSystem;

public class FixXRPlayer
{
    public static void Execute()
    {
        // 1. Assign XRI Default Input Actions to InputActionManager
        var inputActionManagerGo = GameObject.Find("XR Player/Input Action Manager");
        if (inputActionManagerGo != null)
        {
            var manager = inputActionManagerGo.GetComponent<InputActionManager>();
            if (manager != null)
            {
                var guids = AssetDatabase.FindAssets("XRI Default Input Actions t:InputActionAsset");
                if (guids.Length > 0)
                {
                    var path = AssetDatabase.GUIDToAssetPath(guids[0]);
                    var asset = AssetDatabase.LoadAssetAtPath<InputActionAsset>(path);
                    if (asset != null)
                    {
                        if (manager.actionAssets == null)
                        {
                            manager.actionAssets = new System.Collections.Generic.List<InputActionAsset>();
                        }
                        if (!manager.actionAssets.Contains(asset))
                        {
                            manager.actionAssets.Add(asset);
                            Debug.Log("Assigned XRI Default Input Actions to InputActionManager.");
                        }
                        
                        // Remove nulls
                        manager.actionAssets.RemoveAll(a => a == null);
                        EditorUtility.SetDirty(manager);
                    }
                }
            }
        }

        // 2. Add ActionBasedContinuousMoveProvider and CharacterController to XR Origin
        var xrOriginGo = GameObject.Find("XR Player/XR Origin");
        if (xrOriginGo != null)
        {
            var moveProvider = xrOriginGo.GetComponent<ActionBasedContinuousMoveProvider>();
            if (moveProvider == null)
            {
                moveProvider = xrOriginGo.AddComponent<ActionBasedContinuousMoveProvider>();
                Debug.Log("Added ActionBasedContinuousMoveProvider to XR Origin.");
            }

            var characterController = xrOriginGo.GetComponent<CharacterController>();
            if (characterController == null)
            {
                characterController = xrOriginGo.AddComponent<CharacterController>();
                characterController.center = new Vector3(0, 1, 0);
                characterController.radius = 0.2f;
                characterController.height = 2f;
                Debug.Log("Added CharacterController to XR Origin.");
            }

            var driver = xrOriginGo.GetComponent<CharacterControllerDriver>();
            if (driver == null)
            {
                driver = xrOriginGo.AddComponent<CharacterControllerDriver>();
                Debug.Log("Added CharacterControllerDriver to XR Origin.");
            }

            // Assign input actions to moveProvider
            var guids = AssetDatabase.FindAssets("XRI Default Input Actions t:InputActionAsset");
            if (guids.Length > 0)
            {
                var path = AssetDatabase.GUIDToAssetPath(guids[0]);
                var asset = AssetDatabase.LoadAssetAtPath<InputActionAsset>(path);
                if (asset != null)
                {
                    var moveAction = asset.FindAction("XRI LeftHand Locomotion/Move");
                    if (moveAction != null)
                    {
                        moveProvider.leftHandMoveAction = new InputActionProperty(moveAction);
                    }
                    var rightMoveAction = asset.FindAction("XRI RightHand Locomotion/Move");
                    if (rightMoveAction != null)
                    {
                        moveProvider.rightHandMoveAction = new InputActionProperty(rightMoveAction);
                    }
                    EditorUtility.SetDirty(moveProvider);
                }
            }
        }
    }
}