using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class VacuumMinigame : MonoBehaviour
{
    public Transform vacuumHead;
    public float suckRadius = 0.5f;
    public LayerMask dirtLayer;
    private string returnScene = "Apartment";
    public float timeLimit = 30f;

    int dirtLeft;
    float timeLeft;
    bool finished;

    void Start()
    {
        dirtLeft = GameObject.FindGameObjectsWithTag("Dirt").Length;
        timeLeft = timeLimit;
    }

    void Update()
    {
        if (finished) return;

        timeLeft -= Time.deltaTime;

        
            Vector2 pos = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
            vacuumHead.position = pos;

            foreach (var d in Physics2D.OverlapCircleAll(pos, suckRadius, dirtLayer))
            {
                Destroy(d.gameObject);
                dirtLeft--;
            }
        

        if (dirtLeft <= 0) Finish(true);
        else if (timeLeft <= 0) Finish(false);
    }

    void Finish(bool won)
    {
        finished = true;
        Debug.Log(won ? "Room cleaned!" : "Time's up!");
        SceneManager.LoadScene(returnScene);
    }

    void OnGUI()
    {
        GUIStyle style = new GUIStyle(GUI.skin.label);
        style.fontSize = 64;
        style.normal.textColor = Color.white;
        GUI.Label(new Rect(20, 40, 400, 100), "Time: " + Mathf.CeilToInt(Mathf.Max(timeLeft, 0)), style);
    }
}