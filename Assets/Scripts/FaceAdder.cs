using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.XR.ARFoundation;

[RequireComponent(typeof(ARFace))]
public class FaceAdder : MonoBehaviour
{

    [SerializeField]
    GameObject m_SpawnedObject;

    [SerializeField, Range(0.01f, 1f)]
    float m_SpawnedObjectScale = 0.1f;

    [SerializeField]
    List<int> faceIndices = new() { 0, 57 };


    List<Transform> objects;


    Transform GetObject(int i)
    {
        if (objects[i] != null) return objects[i];
        objects[i] = Instantiate(m_SpawnedObject).transform;
        objects[i].transform.localScale = Vector3.one * m_SpawnedObjectScale;
        return objects[i];
    }


    void Awake()
    {
        objects = new(Enumerable.Repeat<Transform>(null, faceIndices.Count));

        var face = GetComponent<ARFace>();
        face.updated += (ARFaceUpdatedEventArgs eventArgs) =>
        {
            for (int i = 0; i < faceIndices.Count; ++i)
            {
                var obj = GetObject(i);
                obj.position = face.transform.TransformPoint(face.vertices[faceIndices[i]]);
            }
        };
    }

    void OnDisable()
    {
        objects.ForEach((o) => { if (o != null) Destroy(o.gameObject); });
    }
}
