using UnityEditor;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Inputs;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.InputSystem;

public class FixXRPlayer2
{
    public static void Execute()
    {
        var xrOriginGo = GameObject.Find("XR Player/XR Origin");
        if (xrOriginGo != null)
        {
            var moveProvider = xrOriginGo.GetComponent<ActionBasedContinuousMoveProvider>();
            if (moveProvider != null)
            {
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
                        Debug.Log("Assigned move actions to ActionBasedContinuousMoveProvider.");
                    }
                }
            }
        }
    }
}