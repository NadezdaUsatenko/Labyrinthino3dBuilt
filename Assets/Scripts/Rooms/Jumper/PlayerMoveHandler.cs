using UnityEngine;
[RequireComponent(typeof(CharacterController))]
public class PlayerMoveHandler : MonoBehaviour
{
    private CharacterController _controller;
    private Vector3 _inputAxis;
    private Vector3 _surfaceAxis;
    public void Awake()
    {
        _controller = GetComponent<CharacterController>();
    }
    public void Update()
    {
        _controller.Move(_inputAxis * Time.deltaTime + _surfaceAxis);
        _surfaceAxis = Vector3.zero;
    }


    public void SetInputAxis(Vector3 movement)
    {
        _inputAxis = movement;
    }
    public void SetSurfaceAxis(Vector3 movement)
    {
        _surfaceAxis = movement;
    }
}
