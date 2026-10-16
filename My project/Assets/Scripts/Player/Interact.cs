using TMPro.Examples;
using UnityEngine;

public class Interact : MonoBehaviour
{
    public GameObject backpack;
    public GameObject dropPos;
    public GameObject playerCam;
    private GameObject groundedItems;
    public KeyCode pickUpKey = KeyCode.E;
    public KeyCode doorInteract = KeyCode.F;
    public CrosshairHandler crossHair;
    public int maxDistance = 10;

    void Start()
    {
        groundedItems = GameObject.Find("GroundedItems");
        crossHair = GameObject.FindGameObjectWithTag("Crosshair").GetComponent<CrosshairHandler>();
    }
    void Update()
    {
        string text = "None";
        Ray ray = new Ray(playerCam.transform.position + playerCam.transform.forward*0.1f, playerCam.transform.forward);
        if(Physics.Raycast(ray, out RaycastHit hit, maxDistance))
        {
            if(hit.transform.tag == "Door")
            {
                text = $"Door ({doorInteract.ToString()})";
                if (Input.GetKeyDown(doorInteract))
                {
                    hit.transform.parent.transform.GetComponent<DoorHandler>().DoorInteract();
                }
            }
            else if (hit.transform.IsChildOf(groundedItems.transform) && hit.transform.tag == "Item")
            {
                text = hit.transform.name;
                if (Input.GetKeyDown(pickUpKey))
                {
                    PickUp(hit.transform);
                }
            }
            crossHair.DisplayText(text);
            print( "Object name: " + hit.transform.name + "Object tag: " + hit.transform.tag);
        }
        else
        {
            text = "None";
            crossHair.DisplayText(text);
        }
    }

    private void PickUp(Transform item)
    {
        item.SetParent(backpack.transform);
        item.transform.GetComponent<Rigidbody>().isKinematic = true;
        item.transform.GetComponentInChildren<BoxCollider>().enabled = false;
        item.localPosition = Vector3.zero;
        item.localRotation = Quaternion.identity;
    }
}
