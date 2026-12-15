using UnityEngine;

public class Towerplace : MonoBehaviour
{
    
    void Start()
    {
               Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);

        if (Physics.Raycast(ray, out RaycastHit raycastHit, float.MaxValue))
        {   
            Vector3 target = new Vector3(raycastHit.point.x, transform.position.y, raycastHit.point.z);
            transform.LookAt(target);
        }
    }

    
    void Update()
    {
        if(Input.GetKey(KeyCode.E));
    }
}
