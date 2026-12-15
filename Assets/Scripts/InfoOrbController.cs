using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

public class InfoOrbController : MonoBehaviour
{
    [SerializeField] Canvas _infoPanel;

    [SerializeField] XRSimpleInteractable _orbInteractible;

    [SerializeField] AudioSource _audioSource;

    [SerializeField] AudioClip _orbInteractionSound;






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

        if (_audioSource != null && _orbInteractionSound != null)
        {
            _audioSource.PlayOneShot(_orbInteractionSound);
        }

    }

    
}
