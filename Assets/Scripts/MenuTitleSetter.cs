using NaughtyAttributes;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(TextMeshProUGUI))]
public class MenuTitleSetter : MonoBehaviour
{
    [SerializeField]
    string m_Prefix = "Practiсe";


    TextMeshProUGUI text;

    void Reset() => UpdateTitle();
    void Awake() => UpdateTitle();


    [Button("Set Title")]
    void UpdateTitle()
    {
        if (text == null)
            text = GetComponent<TextMeshProUGUI>();
        text.text = m_Prefix + " v" + Application.version;
    }
}
