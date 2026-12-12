using UnityEngine;
using UnityEngine.SceneManagement;
public class TasksManager : MonoBehaviour
{
    [SerializeField] private TasksTracker _tasksTracker;
    [SerializeField] private Doors _doors;
    [SerializeField] private GameObject _passwordFragment;
    [SerializeField] private string _jumper = "Jumper";


    private bool _isPickupCompleted = false;
    private bool _isDeliveryCompleted = false;
    private bool _isPasswordCollected = false;

    private void Start()
    {
        if (SceneManager.GetActiveScene().name != _jumper)
        {
            // Фрагмент пока недоступен.
         _passwordFragment.SetActive(false);

        }
        
    }

    private void Update()
    {
        if (CarryItem.IsCarrying && !_isPickupCompleted)
        {
            _tasksTracker.CompletedTask();
            _isPickupCompleted = true;
        }
    }

    // Вызывается после доставки шара.
    public void CompletedDelivery()
    {
        if (_isDeliveryCompleted)
            return;

        _isDeliveryCompleted = true;

        _tasksTracker.CompletedTask();

        // Появляется фрагмент пароля.
        _passwordFragment.SetActive(true);
    }

    // Вызывается после подбора фрагмента.
    public void CompletedPassword()
    {
        if (_isPasswordCollected)
            return;

        _isPasswordCollected = true;

        _tasksTracker.CompletedTask();

        // Разблокируем дверь.
        _doors.UnLockDoor();
    }

    // Вызывается после перехода через дверь.
    public void CompletedExit()
    {
        _tasksTracker.CompletedTask();
    }
}