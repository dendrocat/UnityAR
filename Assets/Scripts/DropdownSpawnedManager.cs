using TMPro;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(TMP_Dropdown))]
public class DropdownSpawnedManager : MonoBehaviour
{
    [SerializeField]
    SpawnedObjectManager m_SpawnedManager;

    TMP_Dropdown m_Dropdown;

    void Awake()
    {
        m_Dropdown = GetComponent<TMP_Dropdown>();
    }

    void Start()
    {
        m_Dropdown.AddOptions(m_SpawnedManager.Prefabs.ConvertAll((GameObject go) => go.name));
        m_Dropdown.value = m_SpawnedManager.Index;

        m_Dropdown.onValueChanged.AddListener(m_SpawnedManager.SetSpawnedIndex);
    }

    void Update()
    {
        m_SpawnedManager.CanSpawn = !m_Dropdown.IsExpanded;
    }


}
