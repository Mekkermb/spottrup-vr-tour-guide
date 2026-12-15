using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactors;
using UnityEngine.XR.Interaction.Toolkit.Interactors.Visuals;

/// <summary>
/// Component which manages the interactors' visibility 
/// </summary>
public class ControllerManager : MonoBehaviour
{
    [SerializeField]
    [Tooltip("The teleportation interactor to activate/deactivate")]
    //<summary>
    // The teleportation interactor to manage
    //</summary>
    private XRRayInteractor _teleportInteractor;

    [SerializeField]
    [Tooltip("The input action for teleportation")]
    //<summary>
    // The input action for teleportation
    //</summary>
    private InputActionReference _teleportAction;



    //<summary>
    // Flag to indicate whether the teleport interactor should be deactivated on next update
    //</summary>
    bool delayedTeleportCancel;


    // <summary>
    // Subcscribes to relevant events for change in interactor visibility and sets up their initial state
    // </summary>
    public void OnEnable()
    {
        if (_teleportInteractor != null)
        {
            _teleportInteractor.gameObject.SetActive(false);
        }

        if (_teleportAction != null)
        {
            _teleportAction.action.performed += OnTeleportPressed;
            _teleportAction.action.canceled += OnTeleportCanceled;
        }

    }


    // <summary>
    // Unsubscribes from events to avoid null reference exceptions when the object is disabled
    // </summary>
    public void OnDisable()
    {
        if (_teleportAction != null)
        {
            _teleportAction.action.performed -= OnTeleportPressed;
            _teleportAction.action.canceled -= OnTeleportCanceled;
        }

    }


    // <summary>
    // Enables the teleport interactor
    // </summary>
    void OnTeleportPressed(InputAction.CallbackContext context)
    {
        delayedTeleportCancel = false;

        if (_teleportInteractor != null)
        {
            _teleportInteractor.gameObject.SetActive(true);
        }
    }


    // <summary>
    // Flags the teleport interactor for deactivation on the next update
    // </summary>
    void OnTeleportCanceled(InputAction.CallbackContext context)
    {
        delayedTeleportCancel = true;
    }

    // <summary>
    // Deactivates the teleport interactor if it has been flagged for deactivation
    // </summary>
    public void Update()
    {
        if (delayedTeleportCancel == true)
        {
            _teleportInteractor.gameObject.SetActive(false);
        }
    }


}
