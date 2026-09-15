using Unity.Hierarchy;
using UnityEngine;

public class Item : MonoBehaviour
{
    public GameObject gameItem;
    public Vector3 handPosition;
    private GameObject backpack;
    public bool inventoryFull = false;
    private void Start()
    {
        backpack = GameObject.Find("Backpack");
    }

    public void OnTriggerEnter(Collider other)
    {
        if(other.tag == "Player")
        {
            print("Touched " + other.name);
            other.transform.SetParent(backpack.transform);
            other.transform.position = handPosition;
        }
    }
}
