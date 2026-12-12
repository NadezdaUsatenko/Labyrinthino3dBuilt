using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(Collider))]
[RequireComponent(typeof(Rigidbody))]
public class CarryItem : InteractableObject
{
    public static bool IsCarrying = false;
    public static CarryItem Current { get; private set; }

    [SerializeField] private Transform _holdPoint;
    [SerializeField] private UnityEvent _onDelivered;

    private Collider _collider;
    private Rigidbody _rb;

    void Awake()
    {
        _collider = GetComponent<Collider>();
        _rb = GetComponent<Rigidbody>();
    }

    void OnDestroy()
    {
        if (Current == this) Current = null;
        if (Current == null) IsCarrying = false;
    }

    public override bool CanInteract()
    {
        return !IsCarrying;
    }

    public override void Interact()
    {
        if (IsCarrying) return;

        IsCarrying = true;
        Current = this;

        transform.SetParent(_holdPoint);
        transform.localPosition = Vector3.zero;
        transform.localRotation = Quaternion.identity;

       // _collider.enabled = false;
        _rb.isKinematic = true;
    }

    public static bool TryDeliverCurrent()
    {
        if (Current == null) return false;
        Current.Deliver();
        return true;
    }

    public void Deliver()
    {
        IsCarrying = false;
        Current = null;

        _onDelivered.Invoke();

        Destroy(gameObject);
    }
}