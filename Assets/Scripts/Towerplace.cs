using UnityEngine;

public class Towerplace : MonoBehaviour
{
    public GameObject TowerA;

    void Update()
    {
<<<<<<< Updated upstream
        if(Input.GetKey(KeyCode.E));
=======
        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);

            if (Physics.Raycast(ray, out RaycastHit raycastHit, float.MaxValue, ~LayerMask.GetMask()))
            {
                Vector3 target = new Vector3(raycastHit.point.x, raycastHit.point.y + 1.65f, raycastHit.point.z);
                

            
                Instantiate(TowerA, target, Quaternion.identity);
            }
        }
>>>>>>> Stashed changes
    }
}
