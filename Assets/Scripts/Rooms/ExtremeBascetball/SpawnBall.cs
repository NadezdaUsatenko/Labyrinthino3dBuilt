using System.Collections;
using UnityEngine;
using System.Collections.Generic;

public class SpawnBall : MonoBehaviour
{
    [SerializeField] private HoldBall _holdBall;
    [SerializeField] private float _respawnTime = 2f;
    [SerializeField] private int _maxBalls = 10;
    private List<GameObject> _balls = new List<GameObject>();

    private void Start()
    {
        GameObject newBall = _holdBall.CreateBall();
        _balls.Add(newBall);
    }
    public void Respawn()
    {
        StartCoroutine(WaitForRespawn());
    }

    private IEnumerator WaitForRespawn()
    {
       yield return new WaitForSeconds(_respawnTime);
        GameObject newBall =  _holdBall.CreateBall();
        if(newBall != null)
        { 
            _balls.Add(newBall);
            if(_balls.Count > _maxBalls)
            {
                GameObject oldestBall = _balls[0];
                Destroy(oldestBall);
                _balls.RemoveAt(0);
            }
        }
       
        

    }
}
