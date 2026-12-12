using UnityEngine;

public abstract class InteractableSelector : MonoBehaviour
{
    public InteractableObject CurrentObject
    {
        get => _currentObject;
        protected set
        {
            // Если объект изменился, обновляем подсветку
            if (_currentObject != value)
            {
                if (_currentObject != null)
                {
                    _currentObject.Highlight(false);
                }

                _currentObject = value;

                if (_currentObject != null)
                {
                    _currentObject.Highlight(true);
                }
            }
        }
    }
    private InteractableObject _currentObject;

    public void Clear()
    {
        _currentObject = null;
    }
}
