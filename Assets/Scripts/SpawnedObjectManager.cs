using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class SpawnedObjectManager : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI text;

    [SerializeField]
    List<GameObject> m_Prefabs;

    public List<GameObject> Prefabs => m_Prefabs;

    int m_Index = 0;
    public int Index => m_Index;

    [SerializeField, Range(1, 10)] int maxSpawned = 4;


    List<GameObject> m_Spawned = new();
    int spawned_index = 0;

    void UpdateText()
    {
        text.text = $"CanSpawn: {CanSpawn}\n";
        text.text += $"Spawned: {m_Spawned.Count}. Max Spawned: {maxSpawned}";
    }


    Coroutine delay = null;
    bool canSpawn = true;
    public bool CanSpawn
    {
        get => canSpawn;
        set
        {
            if (canSpawn || delay == null) canSpawn = value;
        }
    }
    IEnumerator DelaySpawn()
    {
        yield return new WaitForSecondsRealtime(.5f);
        CanSpawn = true;
        delay = null;
    }


    public void Spawn(Pose p)
    {
        if (!CanSpawn) return;
        CanSpawn = false;
        if (m_Spawned.Count < maxSpawned)
        {
            var obj = Instantiate(m_Prefabs[m_Index]);
            obj.transform.localScale = Vector3.one * .3f;
            m_Spawned.Add(obj);
        }
        m_Spawned[spawned_index++].transform.SetPositionAndRotation(p.position, p.rotation);
        spawned_index %= maxSpawned;

        delay = StartCoroutine(DelaySpawn());
    }

    public void SetSpawnedIndex(int index)
    {
        m_Index = index;
    }

    void Update() => UpdateText();
}
