using UnityEngine;

public class PlayerBall : MonoBehaviour
{
    [SerializeField] private Renderer _ballRenderer;

    [SerializeField] private EnumColors _currentColor;

    public EnumColors CurrentColor => _currentColor;

    [SerializeField] private Material _redMaterial;
    [SerializeField] private Material _yellowMaterial;
    [SerializeField] private Material _blueMaterial;

    public void ChangeColor(EnumColors newColor)
    {
        _currentColor = newColor;

        switch (_currentColor)
        {
            case EnumColors.Red:
                _ballRenderer.material = _redMaterial;
                break;

            case EnumColors.Yellow:
                _ballRenderer.material = _yellowMaterial;
                break;

            case EnumColors.Blue:
                _ballRenderer.material = _blueMaterial;
                break;
        }
    }
}