using UnityEngine;
using static UnityEngine.Mathf;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;


public class PlayerController : MonoBehaviour
{
    public float speed;
    public GameObject interactPoint;

    public float interactRadius;
    public LayerMask interactLayer;

    public GameObject Sprite;

    Rigidbody2D rb;
    InputAction moveAction;
    InputAction interactAction;


    Vector2 lastMove;
    int activeAxis = 0;
    int facing = 0; // 0:up, 1:right, 2:down, 3:left

    private GameObject DDOL;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        moveAction = InputSystem.actions.FindAction("Move");
        interactAction = InputSystem.actions.FindAction("Interact");
        DDOL = GameObject.Find("DDOL");
        transform.position = DDOL.GetComponent<MainManager>().getPos();
        transform.eulerAngles = new Vector3(0.0f, 0.0f, 0.0f);
        Sprite.transform.eulerAngles = new Vector3(0.0f, 0.0f, 0.0f);
        
    }

    // Update is called once per frame
    void Update()
    {
        
        //movement
        int x = RoundToInt(moveAction.ReadValue<Vector2>().x);
        int y = RoundToInt(moveAction.ReadValue<Vector2>().y);

        
        //makes movement cardinal only
        if(x != lastMove.x & x != 0)
        {
            rb.linearVelocity = new Vector2(speed*x, 0);
            activeAxis = 0;
            facing = (x>0)? 1:3;
        }
        else if(y != lastMove.y & y != 0)
        {
            rb.linearVelocity = new Vector2(0, speed*y);
            activeAxis = 1;
            facing = (y>0)? 0:2;
        }
        else if (activeAxis == 0)
        {
            if(x!=0)
            {
                rb.linearVelocity = new Vector2(speed*x, 0);
                facing = (x>0)? 1:3;
            }else if (y != 0)
            {
                rb.linearVelocity = new Vector2(0, speed*y);
                activeAxis = 1;
                facing = (y>0)? 0:2;
            }  
        }
        else
        {
            if(y!=0)
            {
                rb.linearVelocity = new Vector2(0, speed*y);
                facing = (y>0)? 0:2;
            }else if (x != 0)
            {
                rb.linearVelocity = new Vector2(speed*x, 0);
                activeAxis = 1;
                facing = (x>0)? 1:3;
            }
        }
        lastMove = new Vector2(x,y);


        //rotate
        switch(facing){ // 0:up, 1:right, 2:down, 3:left
            case 0:
                transform.eulerAngles = new Vector3(0.0f, 0.0f, 0.0f);
                Sprite.transform.eulerAngles = new Vector3(0.0f, 0.0f, 0.0f);
            break;
            case 1:
                transform.eulerAngles = new Vector3(0.0f, 0.0f, -90.0f);
                Sprite.transform.eulerAngles = new Vector3(0.0f, 0.0f, 0.0f);
            break;
            case 2:
                transform.eulerAngles = new Vector3(0.0f, 0.0f, 180.0f);
                Sprite.transform.eulerAngles = new Vector3(0.0f, 0.0f, 0.0f);
            break;
            case 3:
                transform.eulerAngles = new Vector3(0.0f, 0.0f, 90.0f);
                Sprite.transform.eulerAngles = new Vector3(0.0f, 180.0f, 0.0f);
            break;
        }
        
        //use actions
        if (interactAction.IsPressed())
        {
            Collider2D[] interacts = Physics2D.OverlapCircleAll(interactPoint.transform.position, interactRadius, interactLayer);
                foreach(Collider2D item in interacts)
                {
                // switch scenes
                DDOL.GetComponent<MainManager>().setPos(transform.position);
                SceneInteractable s = item.GetComponent<SceneInteractable>();
                if (s != null) s.Interact();
            }
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.DrawWireSphere(interactPoint.transform.position, interactRadius);
    }
}
