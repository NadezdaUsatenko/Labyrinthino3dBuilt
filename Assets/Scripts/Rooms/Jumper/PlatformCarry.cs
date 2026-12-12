
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlatformCarry : MonoBehaviour
{
    private CharacterController _controller;
    private PlayerMoveHandler _moveHandler;

    private Transform _platform;

    private Vector3 _lastPlatformPosition;

    private void Awake()
    {
        _controller = GetComponent<CharacterController>();
        _moveHandler = GetComponent<PlayerMoveHandler>();
    }

    private void Update()
    {
        if (_platform == null) return;
       

        if (!_controller.isGrounded)
        {
            _platform = null;
            return;
        }

        Vector3 platformMovement = _platform.position - _lastPlatformPosition;
        

        _moveHandler.SetSurfaceAxis(platformMovement);
    

        _lastPlatformPosition = _platform.position;
    }

    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if (hit.normal.y > 0.5f)
        {
            if (hit.collider.CompareTag("MovingPlatform"))
            {
                if (hit.collider.transform != _platform)
                {
                    Debug.Log("Касание c платформой: " + hit.collider.tag);
                    _platform = hit.collider.transform;
                    _lastPlatformPosition = _platform.position;
                }
            }
            else
            {
                _platform = null;
            }
        }
    }
   
}


/*
 * 
 * class PlayerMoveHandler is
 *      method SetInputAxis(Vector3);
 *      method SetSurfaceAxis(Vector3);
 *      
 *      method Update() -> _controller.Move(inputAxis + surfaceAxis);
 */