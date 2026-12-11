using UnityEngine;
public class MainManager : MonoBehaviour
{
    //USE FOR GLOBAL VARS (make getters and setters for each var needed)

    public static MainManager Instance;
    private static float timer = 100;
    public static Vector2 position = new Vector2(-5.59f, -3.12f);

    private void Awake() //Makes persist across all scenes
    {
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void Update(){
        timer = timer - Time.deltaTime;
    }

    public void setTime(float a)
    {
        timer = a;
    }
    public float getTime()
    {
        return timer;
    }
    public void setPos(Vector2 pos){
        position = pos;
    }
    public Vector2 getPos(){
        return position;
    }
}