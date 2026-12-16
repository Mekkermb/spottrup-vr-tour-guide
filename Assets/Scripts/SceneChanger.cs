using UnityEngine;
using UnityEngine.UI;
using TMPro;

public enum SceneName
{
    AudienceHall,
    Bridge,
    Chapel,
    Gaard,
    GreatHall
}

public class SceneChanger : MonoBehaviour
{
    [SerializeField] 
    SceneName _sceneToLoad;

    [SerializeField]
    Button _sceneChangeButton;

    [SerializeField]
    TextMeshProUGUI _panelText;

    void OnEnable()
    {
        _sceneChangeButton.onClick.AddListener(LoadScene);
        _panelText.text = "Go to\n" + _sceneToLoad.ToString();
    }

    void OnDisable()
    {
        _sceneChangeButton.onClick.RemoveListener(LoadScene);
    }
   
    public void LoadScene()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(_sceneToLoad.ToString());
    }



}
