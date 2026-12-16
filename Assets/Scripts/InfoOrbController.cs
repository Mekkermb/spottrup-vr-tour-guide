using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

// <summary>
// InfoOrbController is responsible for logic related to interacting with the info orb, including displaying the info panel and playing a sound effect when the orb is selected.
// </summary>
public class InfoOrbController : MonoBehaviour
{
    [SerializeField] Canvas _infoPanel;

    [SerializeField] XRSimpleInteractable _orbInteractible;

    [SerializeField] AudioSource _audioSource;

    [Tooltip("The sound effect to play when the info orb is selected")]
    // <summary>
    // The sound effect to play when the info orb is selected
    // </summary>
    [SerializeField] AudioClip _orbInteractionSound;





    // <summary>
    // Subscribes to the selectEntered event of the orb interactable and sets the initial state of the info orb and info panel.
    // </summary>
    public void OnEnable()
    {   
        _infoPanel.gameObject.SetActive(false);
        _orbInteractible.gameObject.SetActive(true);

        _orbInteractible.selectEntered.AddListener(OnSelectEntered);
    }


    // <summary>
    // Unsubscribes from the selectEntered event of the orb interactable to avoid null reference exceptions when the object is disabled.
    // </summary>
    public void OnDisable()
    {
        _orbInteractible.selectEntered.RemoveListener(OnSelectEntered);
    }

    // <summary>
    // Handles the selectEntered event of the orb interactable. Hides the info orb, shows the info panel, and plays a sound effect.
    // </summary>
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
