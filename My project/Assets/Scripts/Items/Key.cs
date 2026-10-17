using UnityEngine;

public class Key : ItemHandler
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ItemDescription("Use to unlock locked doors. Press E to use");
    }
    void Update()
    {
        if (IsInBackpack)
        {
            ItemDescription("Left click to turn on!");
        }
    }
}
