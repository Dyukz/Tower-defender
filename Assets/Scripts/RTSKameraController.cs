using UnityEngine;
using UnityEngine.EventSystems;

public class RTSKameraController : MonoBehaviour
{
    [Header("Kamera-Verknüpfung")]
    public Transform kameraTransform;

    [Header("Bewegung (WASD & Mausrand)")]
    public float panSpeed = 20f;
    public bool mausrandPanAktiv = false;
    public float panBorderThickness = 15f;
    public float bewegungGlaettung = 12f;

    [Header("Karten-Grenzen")]
    public Vector2 kartenMitte = Vector2.zero;
    public Vector2 panLimit = new Vector2(25f, 25f);

    [Header("Zoom (Mausrad)")]
    public float scrollSpeed = 40f;
    public float startZoom = 25f;
    public float minZoom = 12f;
    public float maxZoom = 45f;

    [Header("Neigungswinkel (Live-Slider / R & F / Rechtsklick)")]
    [Range(5f, 89f)] public float neigungsWinkel = 72f;
    [Range(5f, 89f)] public float minNeigungsWinkel = 10f;
    [Range(5f, 89f)] public float maxNeigungsWinkel = 89f;
    public KeyCode steilerTaste = KeyCode.R;
    public KeyCode flacherTaste = KeyCode.F;
    public float neigungsSpeedTaste = 60f;
    public float neigungsSpeedMaus = 4f;
    public bool yAchseInvertieren = false;

    [Header("Horizontale Rotation (Q & E / Rechtsklick)")]
    public float startYRotation = 0f;
    public float rotationsSpeedTaste = 90f;
    public float rotationsSpeedMaus = 4f;
    public float rotationsGlaettung = 12f;

    private Vector3 zielPosition;
    private float zielYRotation;
    private float aktuelleYRotation;
    private float aktuellerNeigungsWinkel;
    private float zielZoom;
    private float aktuellerZoom;
    private bool rotiertMitMaus = false;

    void Start()
    {
        if (kameraTransform == null && Camera.main != null)
        {
            kameraTransform = Camera.main.transform;
        }

        zielPosition = transform.position;
        zielYRotation = startYRotation;
        aktuelleYRotation = startYRotation;
        transform.rotation = Quaternion.Euler(0f, aktuelleYRotation, 0f);

        float minW = Mathf.Min(minNeigungsWinkel, maxNeigungsWinkel);
        float maxW = Mathf.Max(minNeigungsWinkel, maxNeigungsWinkel);
        neigungsWinkel = Mathf.Clamp(neigungsWinkel, minW, maxW);
        aktuellerNeigungsWinkel = neigungsWinkel;

        zielZoom = Mathf.Clamp(startZoom, minZoom, maxZoom);
        aktuellerZoom = zielZoom;

        KameraAusrichtungAktualisieren();
    }

    void Update()
    {
        BewegungVerarbeiten();
        RotationVerarbeiten();
        ZoomVerarbeiten();

        float dt = Time.unscaledDeltaTime;

        float posT = 1f - Mathf.Exp(-bewegungGlaettung * dt);
        transform.position = Vector3.Lerp(transform.position, zielPosition, posT);

        float rotT = 1f - Mathf.Exp(-rotationsGlaettung * dt);
        aktuelleYRotation = Mathf.LerpAngle(aktuelleYRotation, zielYRotation, rotT);
        aktuellerNeigungsWinkel = Mathf.Lerp(aktuellerNeigungsWinkel, neigungsWinkel, rotT);
        transform.rotation = Quaternion.Euler(0f, aktuelleYRotation, 0f);

        aktuellerZoom = Mathf.Lerp(aktuellerZoom, zielZoom, posT);
        KameraAusrichtungAktualisieren();
    }

    void BewegungVerarbeiten()
    {
        float dt = Time.unscaledDeltaTime;
        float eingabeVorwaerts = 0f;
        float eingabeRechts = 0f;

        if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow))
            eingabeVorwaerts += 1f;
        if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow))
            eingabeVorwaerts -= 1f;
        if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow))
            eingabeRechts += 1f;
        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow))
            eingabeRechts -= 1f;

        if (mausrandPanAktiv && Application.isFocused)
        {
            Vector3 maus = Input.mousePosition;
            bool imFenster = maus.x >= 0f && maus.x <= Screen.width && maus.y >= 0f && maus.y <= Screen.height;

            if (imFenster)
            {
                if (maus.y >= Screen.height - panBorderThickness)
                    eingabeVorwaerts += 1f;
                if (maus.y <= panBorderThickness)
                    eingabeVorwaerts -= 1f;
                if (maus.x >= Screen.width - panBorderThickness)
                    eingabeRechts += 1f;
                if (maus.x <= panBorderThickness)
                    eingabeRechts -= 1f;
            }
        }

        Vector3 vorwaerts = transform.forward;
        vorwaerts.y = 0f;
        vorwaerts.Normalize();

        Vector3 rechts = transform.right;
        rechts.y = 0f;
        rechts.Normalize();

        Vector3 richtung = vorwaerts * eingabeVorwaerts + rechts * eingabeRechts;
        if (richtung.sqrMagnitude > 1f)
            richtung.Normalize();

        float zoomFaktor = Mathf.Clamp(aktuellerZoom / Mathf.Max(1f, startZoom), 0.5f, 2f);
        zielPosition += richtung * (panSpeed * zoomFaktor * dt);

        zielPosition.x = Mathf.Clamp(zielPosition.x, kartenMitte.x - panLimit.x, kartenMitte.x + panLimit.x);
        zielPosition.z = Mathf.Clamp(zielPosition.z, kartenMitte.y - panLimit.y, kartenMitte.y + panLimit.y);
    }

    void RotationVerarbeiten()
    {
        float dt = Time.unscaledDeltaTime;

        // Horizontal drehen
        if (Input.GetKey(KeyCode.Q))
            zielYRotation -= rotationsSpeedTaste * dt;
        if (Input.GetKey(KeyCode.E))
            zielYRotation += rotationsSpeedTaste * dt;

        // Neigungswinkel per Taste ändern (R = steiler von oben, F = flacher)
        if (steilerTaste != KeyCode.None && Input.GetKey(steilerTaste))
            neigungsWinkel += neigungsSpeedTaste * dt;
        if (flacherTaste != KeyCode.None && Input.GetKey(flacherTaste))
            neigungsWinkel -= neigungsSpeedTaste * dt;

        // Rechtsklick gedrückt halten zum freien Drehen & Kippen
        if (Input.GetMouseButtonDown(1))
        {
            rotiertMitMaus = EventSystem.current == null || !EventSystem.current.IsPointerOverGameObject();
        }

        if (Input.GetMouseButton(1) && rotiertMitMaus)
        {
            float mausX = Input.GetAxis("Mouse X");
            float mausY = Input.GetAxis("Mouse Y");

            zielYRotation += mausX * rotationsSpeedMaus;

            float yRichtung = yAchseInvertieren ? 1f : -1f;
            neigungsWinkel += mausY * neigungsSpeedMaus * yRichtung;
        }
        else if (!Input.GetMouseButton(1))
        {
            rotiertMitMaus = false;
        }

        float minW = Mathf.Min(minNeigungsWinkel, maxNeigungsWinkel);
        float maxW = Mathf.Max(minNeigungsWinkel, maxNeigungsWinkel);
        neigungsWinkel = Mathf.Clamp(neigungsWinkel, minW, maxW);
    }

    void ZoomVerarbeiten()
    {
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
            return;

        float scroll = Input.GetAxis("Mouse ScrollWheel");
        if (Mathf.Abs(scroll) > 0.0001f)
        {
            zielZoom -= scroll * scrollSpeed;
            zielZoom = Mathf.Clamp(zielZoom, minZoom, maxZoom);
        }
    }

    void KameraAusrichtungAktualisieren()
    {
        if (kameraTransform == null)
            return;

        float rad = aktuellerNeigungsWinkel * Mathf.Deg2Rad;
        float hoehe = Mathf.Sin(rad) * aktuellerZoom;
        float abstandHinten = Mathf.Cos(rad) * aktuellerZoom;

        kameraTransform.localPosition = new Vector3(0f, hoehe, -abstandHinten);
        kameraTransform.localRotation = Quaternion.Euler(aktuellerNeigungsWinkel, 0f, 0f);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Vector3 zentrum = new Vector3(kartenMitte.x, transform.position.y + 0.2f, kartenMitte.y);
        Vector3 groesse = new Vector3(panLimit.x * 2f, 0.1f, panLimit.y * 2f);
        Gizmos.DrawWireCube(zentrum, groesse);
    }
}