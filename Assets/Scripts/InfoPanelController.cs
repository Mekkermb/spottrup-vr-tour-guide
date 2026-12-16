using TMPro;
using UnityEngine;
using UnityEngine.UI;

// <summary>
// Controller for the info panel, responsible for displaying the content from the InfoPanelContent ScriptableObject and setting the world camera for the canvas
// </summary>
public class InfoPanelController : MonoBehaviour
{

    // The UI elements for the info panel
    [SerializeField] TextMeshProUGUI _titleObject;
    [SerializeField] Image _imageObject;
    [SerializeField] TextMeshProUGUI _contentObject;

    [Tooltip("The InfoPanelContent ScriptableObject that holds the content for this info panel")]
    // <summary>
    // The InfoPanelContent ScriptableObject that holds the content for this info panel
    // </summary>
    [SerializeField] InfoPanelContent _infoPanelContent;




    public void OnEnable()
    {
        // Set the world camera for the canvas to the main camera. Avoids us having to set it manually in the inspector for each canvas to avoid rendering issues of UI elements.
        gameObject.GetComponent<Canvas>().worldCamera = Camera.main;


        // Set the content of the info panel based on the InfoPanelContent ScriptableObject
        _titleObject.text = _infoPanelContent.title;
        _imageObject.sprite= _infoPanelContent.image;
        _contentObject.text = _infoPanelContent.content;
    }
}
