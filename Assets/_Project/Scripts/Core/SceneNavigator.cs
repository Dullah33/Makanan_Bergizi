using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Pengelola navigasi antar scene aplikasi secara terpusat (Singleton DontDestroyOnLoad).
/// </summary>
public class SceneNavigator : MonoBehaviour
{
    public const string SCENE_MAIN_MENU = "01_MainMenu";
    public const string SCENE_AR_SCAN = "02_ARScan";
    public const string SCENE_QUIZ = "03_QuizSusunPiring";

    private static SceneNavigator instance;
    public static SceneNavigator Instance
    {
        get
        {
            if (instance == null)
            {
                instance = FindFirstObjectByType<SceneNavigator>();
                if (instance == null)
                {
                    GameObject go = new GameObject(nameof(SceneNavigator));
                    instance = go.AddComponent<SceneNavigator>();
                }
            }
            return instance;
        }
    }

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void LoadScene(string sceneName)
    {
        if (AudioNarrationManager.HasInstance)
            AudioNarrationManager.Instance.StopNarration();

        SceneManager.LoadScene(sceneName);
    }

    public void GoToMainMenu()
    {
        LoadScene(SCENE_MAIN_MENU);
    }

    public void GoToARScan()
    {
        LoadScene(SCENE_AR_SCAN);
    }

    public void GoToQuiz()
    {
        LoadScene(SCENE_QUIZ);
    }

    public void QuitApplication()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
