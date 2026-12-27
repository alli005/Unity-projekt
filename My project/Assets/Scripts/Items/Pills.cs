using Unity.VisualScripting;
using UnityEngine;

public class Pills : ItemHandler
{
    private Transform pillsObject;
    void Start()
    {
        ItemDescription("Use to heal");
    }
    void Update()
    {
        if (IsInBackpack)
        {
            ItemDescription("Use to heal");
            if (Input.GetMouseButtonDown(0))
            { 
                pillsObject = interact.backpack.transform.GetChild(0);
                interact.Drop(interact.backpack.transform.GetChild(0));
                GameObject.Destroy(pillsObject.gameObject);
                player.GetComponent<HealthHandler>().GetHealth(25);
            }
        }
    }
}
