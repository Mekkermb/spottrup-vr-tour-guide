using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

public class ControllerManager : MonoBehaviour
{
    [SerializeField]
    public XRRayInteractor teleportInteractor;

    [SerializeField]
    public InputActionReference teleportAction;

    bool delayedTeleportCancel;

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

    void OnTeleportPressed(InputAction.CallbackContext context)
    {
        delayedTeleportCancel = false;

        if (teleportInteractor != null)
        {
            teleportInteractor.gameObject.SetActive(true);
        }
    }

    void OnTeleportCanceled(InputAction.CallbackContext context)
    {
        delayedTeleportCancel = true;
    }

    public void Update()
    {
        if (delayedTeleportCancel == true)
        {
            teleportInteractor.gameObject.SetActive(false);
        }
    }
}
