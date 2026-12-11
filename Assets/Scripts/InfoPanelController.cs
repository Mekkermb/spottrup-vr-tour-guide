using UnityEngine;
using UnityEngine.UIElements;

public class InfoPanelController : MonoBehaviour
{

    [SerializeField] PanelRenderer _infoPanel;
    [SerializeField] InfoPanelContent _infoPanelContent;


    public void OnEnable()
    {
        _infoPanel.RegisterUIReloadCallback(OnUIReload);
    }

    public void OnDisable()
    {
        _infoPanel.UnregisterUIReloadCallback(OnUIReload);
    }

    void OnUIReload(PanelRenderer renderer, VisualElement rootElement, int version)
    {
        rootElement.Q<Label>("title").text = _infoPanelContent.title;
        rootElement.Q<Image>("image").image = _infoPanelContent.image;
        rootElement.Q<Label>("content").text = _infoPanelContent.content;

    }
}
