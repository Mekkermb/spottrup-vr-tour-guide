using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class InfoPanelController : MonoBehaviour
{

    [SerializeField] TextMeshProUGUI _titleObject;
    [SerializeField] Image _imageObject;
    [SerializeField] TextMeshProUGUI _contentObject;
    [SerializeField] InfoPanelContent _infoPanelContent;




    public void OnEnable()
    {
        _titleObject.text = _infoPanelContent.title;
        _imageObject.sprite= _infoPanelContent.image;
        _contentObject.text = _infoPanelContent.content;
    }
}
