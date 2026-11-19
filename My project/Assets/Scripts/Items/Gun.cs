using Unity.VisualScripting;
using UnityEngine;

public class Gun : ItemHandler
{
    public GameObject shootPart;
    void Update()
    {
        if (IsInBackpack)
        {
            ItemDescription("Shoots stuff");
        }
        if (Input.GetMouseButton(0))
        {
            Shoot();
        }
    }
    private void Shoot()
    {
        Ray ray = new Ray(shootPart.transform.position, shootPart.transform.forward);
        if(Physics.Raycast(ray, out RaycastHit hit))
        {
            if(hit.transform.tag == "Enemy")
            {
                print("Träffade fiendern");
            }
        }
    }
}
