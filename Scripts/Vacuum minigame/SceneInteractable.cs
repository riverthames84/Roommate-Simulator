using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneInteractable : MonoBehaviour
{
    public string sceneToLoad = "Vacuum"; // exact minigame scene name
    public void Interact() { SceneManager.LoadScene(sceneToLoad); }
}