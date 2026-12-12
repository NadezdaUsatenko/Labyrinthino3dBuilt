using UnityEngine;
using UnityEngine.SceneManagement;

public class ColorBarriers : MonoBehaviour
{
    [SerializeField] private EnumColors _barrierColor;
    private void OnTriggerEnter(Collider other)
    {
        if (!CarryItem.IsCarrying)
        {
            RestartScene();
            return;
        }

        PlayerBall playerBall = other.GetComponentInParent<PlayerBall>();

        if (playerBall == null)
            return;
        
        if (playerBall.CurrentColor != _barrierColor)
        {
            RestartScene();
        }
    }
   

    private void RestartScene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex );
    }
}