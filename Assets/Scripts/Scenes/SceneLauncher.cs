using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
[DisallowMultipleComponent]
public class SceneLauncher : MonoBehaviour
{
    [SerializeField]
    SceneDescriptor m_SceneDescriptor;

    Button m_Button;

    void Awake()
    {
        GetButton();
    }

    void GetButton() => m_Button = GetComponent<Button>();

    void OnEnable()
    {
        m_Button.onClick.AddListener(LaunchScene);
    }

    void OnDisable()
    {
        m_Button.onClick.RemoveListener(LaunchScene);
    }

    void ShowAlert(string message)
    {
        Debug.LogError(message);
        AndroidAlert.ShowAlert(message);
    }

    bool SceneExists(string sceneName)
    {
        string scenePath = $"Assets/Scenes/{sceneName}/{sceneName}.unity";
        int buildIndex = SceneUtility.GetBuildIndexByScenePath(scenePath);
        return buildIndex != -1;
    }

    bool Validate()
    {
        if (string.IsNullOrEmpty(m_SceneDescriptor.sceneName))
        {
            ShowAlert($"Scene name is empty or null. Current scene descriptor: {m_SceneDescriptor.name}");
            return false;
        }
        if (!SceneExists(m_SceneDescriptor.sceneName))
        {
            ShowAlert($"Scene with name \"{m_SceneDescriptor.sceneName}\" doesn't exist. Current scene descriptor: {m_SceneDescriptor.name}");
            return false;
        }
        return true;
    }

    void LaunchScene()
    {
        if (!Validate()) return;
        Debug.Log($"Loading scene: {m_SceneDescriptor.sceneName}");
        SceneManager.LoadScene(m_SceneDescriptor.sceneName, LoadSceneMode.Single);
    }
}
