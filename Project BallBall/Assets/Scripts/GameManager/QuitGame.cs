using UnityEngine;

public class QuitGame : MonoBehaviour
{
    public void QuitGameSession()
    {
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #endif
        Application.Quit();
    }
}
