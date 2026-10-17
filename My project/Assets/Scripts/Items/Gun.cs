using Unity.VisualScripting;
using UnityEngine;

public class Gun : ItemHandler
{
    void Update()
    {
        if (IsInBackpack)
        {
            ItemDescription("Shoots stuff");
        }
    }
}
