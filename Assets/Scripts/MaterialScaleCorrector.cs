using UnityEngine;
using UnityEngine.UI;

public class MaterialScaleCorrector : MonoBehaviour
{
    float _TimeScale;
    const string k_TimeScale = nameof(_TimeScale);


    float _Scale;
    const string k_Scale = nameof(_Scale);

    [SerializeField] Material m_Material;

    [SerializeField]
    Slider m_TimeSlider;
    [SerializeField]
    Slider m_ScaleSlider;

    void Awake()
    {
        _TimeScale = m_Material.GetFloat(k_TimeScale);
        m_TimeSlider.value = _TimeScale;

        _Scale = m_Material.GetFloat(k_Scale);
        m_ScaleSlider.value = _Scale;
    }


    public void OnChangeTimeScale(float value)
    {
        _TimeScale = value;
        m_Material.SetFloat(k_TimeScale, _TimeScale);
    }

    public void OnChangeScale(float value)
    {
        _Scale = value;
        m_Material.SetFloat(k_Scale, _Scale);

    }
}
