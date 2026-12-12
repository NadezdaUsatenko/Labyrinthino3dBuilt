using UnityEngine;

public class FloatingBox : MonoBehaviour
{
    [SerializeField] private float _maxAngle = 15f;

    [SerializeField] private float _speed = 1f;
    private Quaternion _rotation;
    private float _offset;

    void Start()
    {
        _offset = Random.Range(0, Mathf.PI * 2);
        _rotation = transform.localRotation;
    }
    void Update()
    {
        float angle = Mathf.Sin(Time.time  * _speed + _offset) * _maxAngle;
        //transform.localRotation = _rotation * Quaternion.Euler(0f, 0f, angle);
        transform.Rotate(0, 0, angle * Time.deltaTime);
    }
}
