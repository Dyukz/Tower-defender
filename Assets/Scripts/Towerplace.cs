using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class Towerplace : MonoBehaviour
{
    public GameObject TowerA;
    public float mindestAbstand = 2.5f;

    private List<GameObject> platzierteTuerme = new List<GameObject>();

    void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.aktuellerState != GameState.Playing)
            return;

        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
            return;

        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);

            if (Physics.Raycast(ray, out RaycastHit raycastHit, float.MaxValue))
            {
                if (raycastHit.collider.gameObject.layer == LayerMask.NameToLayer("Weg"))
                    return;

                Vector3 target = new Vector3(raycastHit.point.x, raycastHit.point.y + 1.65f, raycastHit.point.z);

                if (!KannHierBauen(target))
                    return;

                int kosten = 10;
                TowerShoot towerShoot = TowerA.GetComponent<TowerShoot>();
                if (towerShoot != null && towerShoot.daten != null)
                {
                    kosten = towerShoot.daten.kosten;
                }

                if (GameManager.Instance != null && !GameManager.Instance.WeizenAusgeben(kosten))
                    return;

                GameObject neuerTurm = Instantiate(TowerA, target, Quaternion.identity);
                platzierteTuerme.Add(neuerTurm);
            }
        }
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