using UnityEngine;

[CreateAssetMenu(fileName = "InfoPanelContent", menuName = "Scriptable Objects/InfoPanelContent")]
public class InfoPanelContent : ScriptableObject
{
    public string title;

    public Texture2D image;
    public string content;


}
