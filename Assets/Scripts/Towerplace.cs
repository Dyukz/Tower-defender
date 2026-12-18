using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class Towerplace : MonoBehaviour
{
    public GameObject[] tuerme;
    public float mindestAbstand = 2.5f;

    [Header("Rechtsklick-Abbrechen")]
    public float rechtsklickDragSchwelle = 8f;
    public float rechtsklickMaxDauer = 0.3f;

    private List<GameObject> platzierteTuerme = new List<GameObject>();
    private int ausgewaehlterIndex = -1;
    private TowerShoot ausgewaehlterTurm;
    private bool rechtsklickAktiv = false;
    private Vector3 rechtsklickStartPos;
    private float rechtsklickStartZeit;

    public int AusgewaehlterIndex => ausgewaehlterIndex;
    public bool IstImBauModus => ausgewaehlterIndex >= 0;
    public TowerShoot AusgewaehlterTurm => ausgewaehlterTurm;

    public static event Action<int> OnAuswahlGeaendert;
    public static event Action<TowerShoot> OnTurmAusgewaehlt;

    void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.aktuellerState != GameState.Playing)
        {
            rechtsklickAktiv = false;
            return;
        }

        if (Input.GetKeyDown(KeyCode.Alpha1) || Input.GetKeyDown(KeyCode.Keypad1))
            SlotUmschalten(0);
        else if (Input.GetKeyDown(KeyCode.Alpha2) || Input.GetKeyDown(KeyCode.Keypad2))
            SlotUmschalten(1);
        else if (Input.GetKeyDown(KeyCode.Alpha3) || Input.GetKeyDown(KeyCode.Keypad3))
            SlotUmschalten(2);
        else if (Input.GetKeyDown(KeyCode.Escape))
        {
            AuswahlSetzen(-1);
            TurmAuswahlSetzen(null);
        }

        if (Input.GetMouseButtonDown(1))
        {
            rechtsklickAktiv = true;
            rechtsklickStartPos = Input.mousePosition;
            rechtsklickStartZeit = Time.unscaledTime;
        }
        else if (Input.GetMouseButtonUp(1) && rechtsklickAktiv)
        {
            rechtsklickAktiv = false;
            float bewegung = Vector2.Distance(rechtsklickStartPos, Input.mousePosition);
            float dauer = Time.unscaledTime - rechtsklickStartZeit;

            if (bewegung <= rechtsklickDragSchwelle && dauer <= rechtsklickMaxDauer)
            {
                AuswahlSetzen(-1);
                TurmAuswahlSetzen(null);
            }
        }

        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
            return;

        if (!Input.GetMouseButtonDown(0))
            return;

        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        bool hatGetroffen = Physics.Raycast(ray, out RaycastHit raycastHit, float.MaxValue, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);

        if (ausgewaehlterIndex < 0)
        {
            if (hatGetroffen)
            {
                TowerShoot getroffenerTurm = raycastHit.collider.GetComponentInParent<TowerShoot>();
                TurmAuswahlSetzen(getroffenerTurm);
            }
            else
            {
                TurmAuswahlSetzen(null);
            }
            return;
        }

        if (!hatGetroffen)
            return;

        GameObject gewaehlterTurm = tuerme[ausgewaehlterIndex];
        if (gewaehlterTurm == null)
            return;

        if (raycastHit.collider.gameObject.layer == LayerMask.NameToLayer("Weg"))
            return;

        if (raycastHit.collider.GetComponentInParent<TowerShoot>() != null)
            return;

        Vector3 target = new Vector3(raycastHit.point.x, raycastHit.point.y + 1.65f, raycastHit.point.z);

        if (!KannHierBauen(target))
            return;

        int kosten = GetTurmKosten(ausgewaehlterIndex);

        if (GameManager.Instance != null && !GameManager.Instance.WeizenAusgeben(kosten))
            return;

        GameObject neuerTurm = Instantiate(gewaehlterTurm, target, Quaternion.identity);
        platzierteTuerme.Add(neuerTurm);
    }

    public void SlotUmschalten(int index)
    {
        if (tuerme == null || index < 0 || index >= tuerme.Length || tuerme[index] == null)
            return;

        if (ausgewaehlterIndex == index)
            AuswahlSetzen(-1);
        else
            AuswahlSetzen(index);
    }

    public void AuswahlSetzen(int index)
    {
        if (index >= 0)
        {
            TurmAuswahlSetzen(null);
        }

        if (ausgewaehlterIndex == index)
            return;

        ausgewaehlterIndex = index;
        OnAuswahlGeaendert?.Invoke(ausgewaehlterIndex);
    }

    public void TurmAuswahlSetzen(TowerShoot turm)
    {
        if (ausgewaehlterTurm == turm)
            return;

        ausgewaehlterTurm = turm;
        OnTurmAusgewaehlt?.Invoke(ausgewaehlterTurm);
    }

    public int GetTurmKosten(int index)
    {
        if (tuerme == null || index < 0 || index >= tuerme.Length || tuerme[index] == null)
            return 0;

        TowerShoot towerShoot = tuerme[index].GetComponent<TowerShoot>();
        if (towerShoot != null && towerShoot.daten != null)
        {
            return towerShoot.daten.kosten;
        }

        return 10;
    }

    bool KannHierBauen(Vector3 position)
    {
        Vector2 neuePos = new Vector2(position.x, position.z);

        for (int i = platzierteTuerme.Count - 1; i >= 0; i--)
        {
            if (platzierteTuerme[i] == null)
            {
                platzierteTuerme.RemoveAt(i);
                continue;
            }

            Vector3 turmPos3D = platzierteTuerme[i].transform.position;
            Vector2 turmPos = new Vector2(turmPos3D.x, turmPos3D.z);

            if (Vector2.Distance(neuePos, turmPos) < mindestAbstand)
            {
                return false;
            }
        }

        return true;
    }
}