using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

/// <summary>
/// Component which manages the teleportation interactor's activation state
/// </summary>
public class ControllerManager : MonoBehaviour
{
    
    [Tooltip("The teleportation interactor to activate/deactivate")]
    //<summary>
    // The teleportation interactor to manage
    //</summary>
    public XRRayInteractor teleportInteractor;

    
    [Tooltip("The input action for teleportation")]
    ///<summary>
    // The input action for teleportation
    //</summary>
    public InputActionReference teleportAction;


    //<summary>
    // Flag to indicate whether the teleport interactor should be deactivated on next update
    //</summary>
    bool delayedTeleportCancel;


    // <summary>
    // Subscribes to the teleport action events and deactivates the teleport interactor on enable
    // </summary>
    public void OnEnable()
    {
        if (teleportInteractor != null)
        {
            teleportInteractor.gameObject.SetActive(false);
        }

        if (teleportAction != null)
        {
            teleportAction.action.performed += OnTeleportPressed;
            teleportAction.action.canceled += OnTeleportCanceled;
        }
    }


    // <summary>
    // Unsubscribes from the teleport action events on disable
    // </summary>
    public void OnDisable()
    {
        if (teleportAction != null)
        {
            teleportAction.action.performed -= OnTeleportPressed;
            teleportAction.action.canceled -= OnTeleportCanceled;
        }
    }


    // <summary>
    // Enables the teleport interactor
    // </summary>
    void OnTeleportPressed(InputAction.CallbackContext context)
    {
        delayedTeleportCancel = false;

        if (teleportInteractor != null)
        {
            teleportInteractor.gameObject.SetActive(true);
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
            teleportInteractor.gameObject.SetActive(false);
        }
    }
}
