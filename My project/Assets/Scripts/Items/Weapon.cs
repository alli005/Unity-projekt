using System.Net;
using UnityEngine;
using UnityEngine.UIElements;

public class Weapon: Item
{
    GameObject item;
    Vector3 handPos;
    public Weapon(GameObject item, Vector3 handPos)
    {
        this.item = item;
        this.handPos = handPos;
    }
}
