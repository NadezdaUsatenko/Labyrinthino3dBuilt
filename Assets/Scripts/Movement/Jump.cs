using UnityEngine;
[RequireComponent(typeof(CharacterController))]
public class Jump : MonoBehaviour
{
    private CharacterController _controller;

    [SerializeField] private float _jumpHeight = 2f;//высота прыжка
    [SerializeField] private float _gravity = 9.81f;
    [SerializeField] private float _verticalSpeed = 0f;//вертикальная скорость
    private bool _jumpRequested = false;
    private bool _isInWater = false;

    public float VerticalVelocity => _verticalSpeed;


    private void Awake()
    {
        _controller = GetComponent<CharacterController>();
    }

    private void Update()
      {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            OnJumpButtonClick();
        }
        if (_jumpRequested && _controller.isGrounded )
        {
            _verticalSpeed = Mathf.Sqrt(2f * _gravity * _jumpHeight);
        }
        else if(_controller.isGrounded)
        {
           
            _verticalSpeed = Mathf.Max(-2, _verticalSpeed);
        }
        _jumpRequested = false;
    
    }
    public void ApplyGravity()
    { 
        _verticalSpeed -= _gravity * Time.deltaTime;
    }

    public void OnJumpButtonClick()
    {
        if (!_controller.isGrounded)
        {
            return;
        }
        if (_isInWater)
        {
            return;
        }
       _jumpRequested = true;
    }
    //private void OnTriggerEnter(Collider other)
    //{
    //    if (other.CompareTag("Water"))
    //    {
    //        _verticalSpeed = 0f;
    //        _isInWater = true;
    //    }
    //}

    //private void OnTriggerExit(Collider other)
    //{
    //    if (other.CompareTag("Water"))
    //    {
    //        _isInWater = false;
           
    //    }
    //}
}
