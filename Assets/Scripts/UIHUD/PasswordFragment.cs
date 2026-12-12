using UnityEngine;
using UnityEngine.UI;

public class PasswordFragment : InteractableObject
{
    [SerializeField] private int _digit;

    [SerializeField] private PasswordTracker _passwordTracker;
    [SerializeField] private TasksManager _tasksManager;
    [SerializeField] private Button _takeBatton;

    public override bool CanInteract()
    {
        return true;
    }

    public override void Interact()
    {
        Debug.Log("Фрагмент нажат");
        // Записываем цифру в трекер пароля.
        _passwordTracker.CollectFragment(_digit);
        Debug.Log("цифра записана");


        // Завершаем текущее задание.
        _tasksManager.CompletedPassword();
        Debug.Log("Задача завершена");
        // Уничтожаем фрагмент.
        Destroy(gameObject);
    }
}