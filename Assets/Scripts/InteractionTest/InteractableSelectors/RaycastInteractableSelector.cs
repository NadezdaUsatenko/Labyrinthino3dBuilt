using UnityEngine;

public class RaycastInteractableSelector : InteractableSelector
{
    [SerializeField] private float _maxDistance = 0.5f;
    [SerializeField] private LayerMask _interactionMask;
    private Camera _cameraMain;


    private void Start()
    {
        _cameraMain = Camera.main;
    }

    private void Update()
    {
        CheckObjects();
    }

    private void CheckObjects()
    {
        Vector3 center = new Vector3(Screen.width / 2, Screen.height / 2, 0);

        // Создаём луч из камеры
        Ray ray = Camera.main.ScreenPointToRay(center);

        // Показываем луч
        Debug.DrawRay(ray.origin, ray.direction * _maxDistance, Color.red);

        if (Physics.Raycast(ray, out RaycastHit hit, _maxDistance, _interactionMask, QueryTriggerInteraction.Ignore))
        {
            if (hit.collider.TryGetComponent(out InteractableObject interactable))
            {
                CurrentObject = interactable;
            }
        }
    }


}
