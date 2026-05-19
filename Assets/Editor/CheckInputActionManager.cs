using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit.Inputs;
using UnityEditor;

public class CheckInputActionManager
{
    public static void Execute()
    {
        var go = GameObject.Find("XR Player/Input Action Manager");
        if (go != null)
        {
            var manager = go.GetComponent<InputActionManager>();
            if (manager != null)
            {
                if (manager.actionAssets != null && manager.actionAssets.Count > 0)
                {
                    foreach (var asset in manager.actionAssets)
                    {
                        Debug.Log("Action Asset: " + (asset != null ? asset.name : "null"));
                    }
                }
                else
                {
                    Debug.Log("No action assets assigned.");
                }
            }
            else
            {
                Debug.Log("No InputActionManager component.");
            }
        }
        else
        {
            Debug.Log("No Input Action Manager object.");
        }
    }
}