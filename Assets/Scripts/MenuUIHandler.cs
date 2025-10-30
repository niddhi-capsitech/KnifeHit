using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEditor;

public class MenuUIHandler : MonoBehaviour
{

    public void StartNew()
    {
        SceneManager.LoadScene(1);
    }

    //quit game
    public void Exit()
    {
#if UNITY_EDITOR
    EditorApplication.ExitPlaymode();

#else
        Application.Quit();

#endif
    }
}
