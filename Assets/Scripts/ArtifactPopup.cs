using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class ArtifactPopup : MonoBehaviour
{
    [Header("UI References")]
    public TextMeshProUGUI titleText;
    public TextMeshProUGUI descriptionText;
    public Image backgroundImage;
    public CanvasGroup canvasGroup;

    private void Start()
    {
        // Debug visibility on start
        Debug.Log($"[ArtifactPopup] Start. Title visible: {titleText?.gameObject.activeInHierarchy}, Alpha: {canvasGroup?.alpha}");
    }

    public void SetContent(string title, string description)
    {
        Debug.Log($"[ArtifactPopup] Setting content: {title}");
        if (titleText != null) titleText.text = title;
        if (descriptionText != null) descriptionText.text = description;
    }

    public void SetAlpha(float alpha)
    {
        if (canvasGroup != null) canvasGroup.alpha = alpha;
    }
}
