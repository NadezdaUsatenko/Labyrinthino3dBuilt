using System.Collections;
using UnityEngine;

public class ThrowBall : MonoBehaviour
{
    [SerializeField] private HoldBall _holdBall;
    [SerializeField] private Camera _camera;
    [SerializeField] private float _speedThrow = 3f;
    [SerializeField] private SpawnBall _spawnBall;

    private Rigidbody _rb;  
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
           Throw();
        }
        
    }
   
    public void Throw() 
    {
        GameObject thrownBall = _holdBall.RemoveBall();
        if (thrownBall != null)
        {
            _rb = thrownBall.GetComponent<Rigidbody>();
            Vector3 direction = _camera.transform.forward;
            _rb.linearVelocity = direction * _speedThrow;
            _spawnBall.Respawn();
        }
    }
  

}
