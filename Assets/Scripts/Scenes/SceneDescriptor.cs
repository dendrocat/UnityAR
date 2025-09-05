using UnityEngine;

[CreateAssetMenu(fileName = "SceneDescriptor", menuName = "Scriptable Objects/SceneDescriptor")]
public class SceneDescriptor : ScriptableObject
{
    [SerializeField]
    string m_SceneName;

    public string sceneName => m_SceneName;
}
