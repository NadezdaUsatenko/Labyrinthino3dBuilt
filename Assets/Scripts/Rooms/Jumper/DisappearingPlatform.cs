using UnityEngine;
using System.Collections;

public class DisappearingPlatform : MonoBehaviour
{
    [SerializeField] private float _activeTime = 6f;
    [SerializeField] private float _inactiveTime = 3f;
    [SerializeField] private LayerMask _playerLayer;
    [SerializeField] private string _playerTag;

    private Collider _platformCollider;
    private Renderer _platformRenderer;

    private bool _isPlayerInside;

    private void Start()
    {
        _platformCollider = GetComponent<Collider>();
        _platformRenderer = GetComponent<Renderer>();

        StartCoroutine(PlatformCycle());
    }

    private IEnumerator PlatformCycle()
    {
        while (true)
        {
            yield return new WaitForSeconds(_activeTime);

            _platformCollider.isTrigger = true;
            _platformRenderer.enabled = false;

            yield return new WaitForSeconds(_inactiveTime);

            yield return new WaitWhile(() => _isPlayerInside);

    //        while (Physics.CheckBox(
    //transform.position + Vector3.up * 0.5f,
    //new Vector3(
    //    transform.localScale.x / 2f,
    //    0.1f,
    //    transform.localScale.z / 2f
    //),
    //transform.rotation,
    //_playerLayer))
    //        {
    //            Debug.Log("Игрок всё ещё находится в зоне платформы");
    //            yield return null;
    //        }

            _platformRenderer.enabled = true;
            _platformCollider.isTrigger = false;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(_playerTag))
        {
            _isPlayerInside = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag(_playerTag))
        {
            _isPlayerInside = false;
        }
    }
}