using UnityEngine;
using System.Collections;

public class MovingPlatform : MonoBehaviour
{
    [SerializeField] private Transform _pointA;
    [SerializeField] private Transform _pointB;

    [SerializeField] private float _speed = 1f;
    [SerializeField] private float _waitTime = 3f;

    private void Start()
    {
        StartCoroutine(MovePlatform());
    }

    private IEnumerator MovePlatform()
    {
        while (true)
        {
            yield return MoveToPoint(_pointB.position);

            yield return new WaitForSeconds(_waitTime);

            yield return MoveToPoint(_pointA.position);

            yield return new WaitForSeconds(_waitTime);
        }
    }

    private IEnumerator MoveToPoint(Vector3 target)
    {
        //Vector3 start = transform.position;

        //for (float t = 0; t <= 1; t += _speed * Time.deltaTime)
        //{
        //    transform.position = Vector3.Lerp(start, target, t);
        //    yield return null;
        //}

        while (Vector3.Distance(transform.position, target) > 0.01f)
        {
            transform.position = Vector3.MoveTowards(
                transform.position,
                target,
                _speed * Time.deltaTime
            );

            yield return null;
        }
    }
    
}