using UnityEngine;
using UnityEngine.InputSystem;


public class DishMovement : MonoBehaviour
{
    public float grab;
    public LayerMask dishes;
    public int DishType;

    void Update(){
        if (Mouse.current.leftButton.isPressed){
            Vector2 MousePos = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
            if(Physics2D.OverlapCircleAll(MousePos, grab, dishes).Length >= 1){
                Physics2D.OverlapCircleAll(MousePos, grab, dishes)[0].gameObject.transform.position = MousePos;
            }
        }
    }

}
