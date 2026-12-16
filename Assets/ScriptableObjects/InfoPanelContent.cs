using UnityEngine;

[CreateAssetMenu(fileName = "InfoPanelContent", menuName = "Scriptable Objects/InfoPanelContent")]
// <summary>
// ScriptableObject to hold the content for an info panel, including title, image, and text content.
// </summary>
public class InfoPanelContent : ScriptableObject
{
    public string title;

    public Sprite image;
    public string content;


}
