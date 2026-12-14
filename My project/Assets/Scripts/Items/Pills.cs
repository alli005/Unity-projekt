using UnityEngine;

public class Pills : ItemHandler
{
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
                
            }
        }
    }
}
