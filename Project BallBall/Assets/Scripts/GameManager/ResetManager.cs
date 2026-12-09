using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class ResetManager : MonoBehaviour
{
    //RESET ACTION IS FOR DEBUG ONLY, RESET SHOULD ONLY BE USED IN MENUS
    public InputAction resetAction;

    void Start()
    {
        resetAction.Enable();
    }

    void Update()
    {
        if(resetAction.triggered)
        {
            ResetScene();
        }
    }

    public void ResetScene()
    {
        Debug.Log("RESETTING SCENE");
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
