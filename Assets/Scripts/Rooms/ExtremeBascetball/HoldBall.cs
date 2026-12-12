using UnityEngine;
using UnityEngine.UI;

public class HoldBall : MonoBehaviour
{
    [SerializeField] private GameObject _prefabBall;
    [SerializeField] private GameObject _holdPoint;
    [SerializeField] private Button _interactButton;
    public bool IsHoldingBall => !_isEmpty;
    private bool _isEmpty = true;
    private GameObject _currentBall;
    private Rigidbody _rb;

    
    public GameObject CreateBall()
    {
        if (!_isEmpty)
        {
            return null;
        }  

        _currentBall =  Instantiate(_prefabBall);
        _rb = _currentBall.GetComponent<Rigidbody>();
        _rb.isKinematic = true;
        _currentBall.transform.SetParent(_holdPoint.transform);
        _currentBall.transform.localPosition = Vector3.zero;
        _isEmpty = false;
        return _currentBall;
        
    }

    public GameObject RemoveBall()
    {
        if (!_isEmpty)
        {
            _currentBall.transform.SetParent(null);
            GameObject ball = _currentBall;
            _rb.isKinematic = false;
            _currentBall = null;
            _isEmpty = true;

            return ball;
         
        }
        else 
        {
            return null;
        }
       
    }

}
