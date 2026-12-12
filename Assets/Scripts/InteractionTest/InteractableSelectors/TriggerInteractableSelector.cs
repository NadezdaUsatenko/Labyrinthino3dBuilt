using UnityEngine;

public class TriggerInteractableSelector : InteractableSelector
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out InteractableObject interactable))
        {
            CurrentObject = interactable;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (CurrentObject != null && other.gameObject == CurrentObject.gameObject)
        {
            CurrentObject = null;
        }
    }
}
