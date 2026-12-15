using UnityEngine;
using UnityEngine.UI;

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

    void OnEnable()
    {
        _sceneChangeButton.onClick.AddListener(LoadScene);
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
