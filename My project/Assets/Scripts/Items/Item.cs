using Unity.Hierarchy;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.UIElements;

[RequireComponent(typeof(Rigidbody))]
public class Item : MonoBehaviour
{
    public Vector3 handPosition;
    public GameObject backpack;
    public GameObject dropPosition;
    private GameObject groundedItems;
    public bool inventoryFull = false;
    public bool isInInventory = false;

    protected virtual void Start()
    {
        groundedItems = GameObject.Find("GroundedItems");
    }

    public void OnTriggerEnter(Collider other)
    {
        print("Touched " + other.name);
        if(other.tag == "Player" && inventoryFull == false)
        {
            
            GetComponent<Rigidbody>().isKinematic = true;
            transform.SetParent(backpack.transform, false);
            transform.localPosition = handPosition;
            transform.localRotation = Quaternion.identity;

            GetComponent<Collider>().enabled = false;
            isInInventory = true;
            inventoryFull = true;

        }
    }
    protected virtual void Update()
    {
        if (Input.GetKeyDown(KeyCode.G))
        {
            DropItem();
        }
    }

    private void DropItem()
    {
        if (isInInventory)
        {
            transform.SetParent(groundedItems.transform);

            transform.position = dropPosition.transform.position;
            transform.rotation = dropPosition.transform.rotation;

            isInInventory = false;
            inventoryFull = false;

            GetComponent<Collider>().enabled = true;
            GetComponent<Rigidbody>().isKinematic = false;
        }

    }
}
