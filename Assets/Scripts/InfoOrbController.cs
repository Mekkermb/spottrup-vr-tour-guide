using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

public class InfoOrbController : MonoBehaviour
{
    [SerializeField] PanelRenderer _infoPanel;

    [SerializeField] XRSimpleInteractable _orbInteractible;

    


    

    public void OnEnable()
    {   
        _infoPanel.gameObject.SetActive(false);
        _orbInteractible.gameObject.SetActive(true);

        _orbInteractible.selectEntered.AddListener(OnSelectEntered);
    }

    public void OnDisable()
    {
        _orbInteractible.selectEntered.RemoveListener(OnSelectEntered);
    }
    

    public void OnSelectEntered(SelectEnterEventArgs args)
    {
        _orbInteractible.gameObject.SetActive(false);
        _infoPanel.gameObject.SetActive(true);

    }

    
}
