using UnityEngine;
using UnityEngine.EventSystems;

public class Joystick : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerMoveHandler
{
    public float Horizontal { get; private set; }//горизонтальное направление
    public float Vertical { get; private set; }
    public RectTransform mushroom;//гриб джойстика
    private bool _onScreen = false; //проверка нажали ли на экран
    private Vector2 _startPoint;// координаты первоначального нажатия на экран

    public void OnPointerDown(PointerEventData data)//произошло нажатие
    {
        _startPoint = data.position;//координаты нажатия 
        _onScreen = true;
    }

    public void OnPointerUp(PointerEventData data)
    {
        _onScreen = false;
        Horizontal = Vertical = 0;
        mushroom.localPosition = Vector2.zero;//при отпускании джойстика грибок возвращается в центр
    }
    public void OnPointerMove(PointerEventData eventData)// обрабатывает перемещение пальца
    {
        if (_onScreen)//если на экран нажали
        {
            mushroom.localPosition = eventData.position - _startPoint; //перемещение грибка(текущие координаты пальца - первоначальное нажатие)
            //ограничение движения
            mushroom.localPosition = Vector3.ClampMagnitude(mushroom.localPosition, 150f);//ограничить длину вектора на макс длину 150
            //получение горизонтального направления
            Horizontal = mushroom.localPosition.x / 150f;
            Vertical = mushroom.localPosition.y / 150f;

        }

    }
}



    

