using UnityEngine;

[RequireComponent(typeof(CanvasGroup))]
public class GameOverJuice : MonoBehaviour
{
    public float fadeDauer = 0.8f;      
        public RectTransform pulsObjekt;    
    public float pulsStaerke = 0.05f;   
    public float pulsTempo = 2.5f;      
    private CanvasGroup canvasGroup;
    private float fadeTimer = 0f;
    private Vector3 originalGroesse;

    void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>();
        if (pulsObjekt != null)
        {
            originalGroesse = pulsObjekt.localScale;
        }
    }


    void OnEnable()
    {
        fadeTimer = 0f;
        canvasGroup.alpha = 0f; 
    }

    void Update()
    {
        
        if (fadeTimer < fadeDauer)
        {
            fadeTimer += Time.unscaledDeltaTime;
            canvasGroup.alpha = Mathf.Clamp01(fadeTimer / fadeDauer);
        }

        
        if (pulsObjekt != null)
        {
            float faktor = 1f + Mathf.Sin(Time.unscaledTime * pulsTempo) * pulsStaerke;
            pulsObjekt.localScale = originalGroesse * faktor;
        }
    }
}