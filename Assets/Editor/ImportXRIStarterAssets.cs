using UnityEditor;
using UnityEditor.PackageManager;
using UnityEditor.PackageManager.Requests;
using UnityEngine;
using System.Linq;

public class ImportXRIStarterAssets
{
    public static void Execute()
    {
        var packageId = "com.unity.xr.interaction.toolkit";
        var samples = UnityEditor.PackageManager.UI.Sample.FindByPackage(packageId, "");
        if (samples != null)
        {
            foreach (var sample in samples)
            {
                if (sample.displayName.Contains("Starter Assets"))
                {
                    if (!sample.isImported)
                    {
                        sample.Import(UnityEditor.PackageManager.UI.Sample.ImportOptions.OverridePreviousImports);
                        Debug.Log("Imported Starter Assets.");
                    }
                    else
                    {
                        Debug.Log("Starter Assets already imported.");
                    }
                }
            }
        }
        else
        {
            Debug.Log("No samples found for " + packageId);
        }
    }
}