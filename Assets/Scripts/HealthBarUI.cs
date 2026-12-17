using UnityEngine;
using UnityEngine.UI;

public class HealthBarUI : MonoBehaviour
{
    public BaseHealth baseHealth;
    public float geschwindigkeit = 6f;

    private Slider slider;
    private float angezeigterWert;

    void Start()
    {
        slider = GetComponent<Slider>();

        if (baseHealth == null)
        {
            baseHealth = FindFirstObjectByType<BaseHealth>();
        }

        if (baseHealth != null && slider != null)
        {
            slider.wholeNumbers = false;
            slider.minValue = 0f;
            slider.maxValue = baseHealth.baseLeben;
            angezeigterWert = baseHealth.baseLeben;
            slider.value = angezeigterWert;
        }
    }

    void Update()
    {
        if (baseHealth == null || slider == null) return;

        float zielWert = Mathf.Max(0f, baseHealth.baseLeben);
        angezeigterWert = Mathf.Lerp(angezeigterWert, zielWert, 1f - Mathf.Exp(-geschwindigkeit * Time.unscaledDeltaTime));

        if (Mathf.Abs(angezeigterWert - zielWert) < 0.01f)
        {
            angezeigterWert = zielWert;
        }

        slider.value = angezeigterWert;
    }
}