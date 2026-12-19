using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
#endif

public class Quit : MonoBehaviour
{
    public void QuitGame()
    {
#if UNITY_EDITOR
        // Stop Play Mode in the Unity Editor
        EditorApplication.isPlaying = false;
#else
            // Quit the application in a build
            Application.Quit();
#endif
    }
}