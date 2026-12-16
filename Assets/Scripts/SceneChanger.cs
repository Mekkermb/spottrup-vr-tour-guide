using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Text.RegularExpressions;

// <summary>
// Enums representing each room in the castle
// </summary>
public enum SceneName
{
    Audienssalen,
    Broen,
    TroensRum,
    Gaarden,
    StorSalen
}

// <summary>
// SceneChanger is responsible for changing the scene when the button is clicked. It also sets the world camera for the canvas to avoid rendering issues of UI elements.
// </summary>
public class SceneChanger : MonoBehaviour
{
    [SerializeField]
    [Tooltip("The scene to load when the button is clicked")]
    // <summary>
    // The scene to load when the button is clicked
    // </summary>
    // <remarks>
    // The SceneName enum is used to represent each room in the castle.
    // This allows for easy selection of the scene to load in the inspector through a dropdown menu.
    // </remarks>
    SceneName _sceneToLoad;

    [SerializeField]
    Button _sceneChangeButton;

    [SerializeField]
    [Tooltip("The TextMeshProUGUI component that displays the name of the scene to load")]
    // <summary>
    // The TextMeshProUGUI component that displays the name of the scene to load
    // </summary>
    TextMeshProUGUI _panelText;


    // <summary>
    // Subscribes to the button click event and sets the panel text to indicate which scene will be loaded based on the selected scene
    // </summary>
    void OnEnable()
    {
        _sceneChangeButton.onClick.AddListener(LoadScene);

        // Regex is used to convert camel case scene names to a normal string with spaces
        _panelText.text = "Gaa til\n" + Regex.Replace(_sceneToLoad.ToString(), "(?!^)([A-Z])", " $1");


        // Set the world camera for the canvas to the main camera. Avoids us having to set it manually in the inspector for each canvas to avoid rendering issues of UI elements.
        gameObject.GetComponent<Canvas>().worldCamera = Camera.main;
    }

    // <summary>
    // Unsubscribes from the button click event to avoid null reference exceptions when the object is disabled
    // </summary>
    void OnDisable()
    {
        _sceneChangeButton.onClick.RemoveListener(LoadScene);
    }

    // <summary>
    // Loads the selected scene when the button is clicked
    // </summary>
    public void LoadScene()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(_sceneToLoad.ToString());
    }



}
