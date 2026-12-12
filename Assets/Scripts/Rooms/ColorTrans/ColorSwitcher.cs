using UnityEngine;

public class ColorSwitcher : MonoBehaviour
{
    [SerializeField] private EnumColors _switcherColor;

    private void OnTriggerEnter(Collider other)
    {
        PlayerBall playerBall = other.GetComponentInParent<PlayerBall>();

        if (playerBall != null)
        {
            playerBall.ChangeColor(_switcherColor);

            Destroy(gameObject);
        }
    }
}