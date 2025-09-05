using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.XR.ARFoundation;

[RequireComponent(typeof(ARTrackedImageManager))]
public class ARImageTracking : MonoBehaviour
{
    [SerializeField, Range(0.01f, 1f)]
    float m_SpawnedObjectScale = 0.1f;

    [SerializeField]
    List<GameObject> m_Prefabs = new();
    Dictionary<string, GameObject> m_DPrefabs = new();
    Dictionary<string, GameObject> m_Spawned = new();


    ARTrackedImageManager m_ImageManager;

    void Awake()
    {
        m_ImageManager = GetComponent<ARTrackedImageManager>();

        foreach (var prefab in m_Prefabs)
        {
            m_DPrefabs[prefab.name] = prefab;
            m_Spawned[prefab.name] = null;
        }
    }

    void OnEnable() { m_ImageManager.trackablesChanged.AddListener(OnTrackablesChanged); }

    void OnDisable() { m_ImageManager.trackablesChanged.RemoveListener(OnTrackablesChanged); }



    void UpdatePos(ARTrackedImage trackedImage)
    {
        GameObject obj;
        var imageName = trackedImage.referenceImage.name;
        obj = m_Spawned[imageName];
        if (obj == null)
        {
            obj = m_Spawned[imageName] = Instantiate(m_DPrefabs[imageName]);
            obj.transform.localScale = Vector3.one * m_SpawnedObjectScale;
        }

        obj.transform.position = trackedImage.pose.position;
        obj.SetActive(true);
    }


    void OnTrackablesChanged(ARTrackablesChangedEventArgs<ARTrackedImage> args)
    {
        foreach (var image in args.added)
            UpdatePos(image);

        foreach (var image in args.updated)
            UpdatePos(image);


        foreach ((_, var image) in args.removed)
        {
            if (m_Spawned.ContainsKey(image.name)) m_Spawned[image.name]?.SetActive(false);
        }
    }
}
