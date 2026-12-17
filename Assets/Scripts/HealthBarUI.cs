using UnityEngine;
using UnityEngine.UI;

public class HealthBarUI : MonoBehaviour
{
    public BaseHealth baseHealth;
    private Slider slider;

    void Start()
    {
        slider = GetComponent<Slider>();

        if (baseHealth == null)
        {
            baseHealth = FindFirstObjectByType<BaseHealth>();
        }

        if (baseHealth != null && slider != null)
        {
            slider.maxValue = baseHealth.baseLeben;
            slider.value = baseHealth.baseLeben;
        }
    }

    void Update()
    {
        if (baseHealth != null && slider != null)
        {
            slider.value = baseHealth.baseLeben;
        }
    }
}