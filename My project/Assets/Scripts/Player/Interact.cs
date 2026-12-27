using NUnit.Framework;
using TMPro.Examples;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class Interact : MonoBehaviour
{
    public GameObject backpack;
    public GameObject dropPos;
    public GameObject playerCam;
    private GameObject groundedItems;
    private GameObject interactions;
    public KeyCode pickUpKey = KeyCode.E;
    public KeyCode doorInteract = KeyCode.F;
    public KeyCode dropKey = KeyCode.G;
    private CrosshairHandler crossHair;
    public int maxDistance = 10;
    public GameObject itemInBackpack;
    private bool hasKey = false;
    public GameObject crossHairobject;
    public bool isHiding = false;

    void Start()
    {
        groundedItems = GameObject.Find("GroundedItems");
        interactions = GameObject.Find("Interactions");
        crossHair = crossHairobject.transform.GetChild(1).transform.GetComponent<CrosshairHandler>();
    }
    void Update()
    {
        string text = "None";
        Ray ray = new Ray(playerCam.transform.position + playerCam.transform.forward*0.1f, playerCam.transform.forward);
        if(Physics.Raycast(ray, out RaycastHit hit, maxDistance))
        {
            if(hit.transform.tag == "Door")
            {
                if (hasKey)
                {
                    text = $"Unlock Door ({doorInteract.ToString()})";
                }
                else
                {
                    text = $"Door ({doorInteract.ToString()})";
                }
                if (Input.GetKeyDown(doorInteract))
                {
                    hit.transform.parent.transform.GetComponent<DoorHandler>().DoorInteract(hasKey);
                }
            }
            else if (hit.transform.tag == "Item")
            {
                text = hit.transform.name;
                if (Input.GetKeyDown(pickUpKey))
                {
                    if(backpack.transform.childCount != 1)
                    {
                        PickUp(hit.transform);  
                    }
                }
            }
            else if (hit.transform.tag == "Button")
            {
                text = "Button " + doorInteract.ToString();
                if (Input.GetKeyDown(doorInteract))
                {
                    hit.transform.GetComponent<ButtonHandler>().ButtonPressed();
                }
            }
            else if (hit.transform.name == "Drawer")
            {
                text = "Drawer " + doorInteract.ToString();
                if (Input.GetKeyDown(doorInteract))
                {
                    hit.transform.parent.transform.parent.transform.GetComponent<DrawerHandler>().Drawer();
                }
            }
            else if (hit.transform.name == "HidingLocker")
            {
                text = "Hide  " + doorInteract.ToString();
                if (Input.GetKeyDown(doorInteract) && isHiding == false)
                {
                    hit.transform.parent.transform.GetComponent<HidingHandler>().Hide(transform.gameObject);
                }
                else if(Input.GetKeyDown(doorInteract) && isHiding == true)
                {
                    hit.transform.parent.transform.GetComponent<HidingHandler>().UnHide(transform.gameObject);
                }
            }
            crossHair.DisplayText(text);
           // print( "Object name: " + hit.transform.name + "Object tag: " + hit.transform.tag);
        }
        else
        {
            text = "None";
            crossHair.DisplayText(text);
        }
        if (Input.GetKeyDown(dropKey))
        {
            if(backpack.transform.childCount == 1)
            {
                Drop(backpack.transform.GetChild(0));    
            }
        }
    }

    private void PickUp(Transform item)
    {
        itemInBackpack = item.gameObject;
        item.SetParent(backpack.transform);
        item.transform.GetComponent<Rigidbody>().isKinematic = true;
        item.transform.GetComponentInChildren<BoxCollider>().enabled = false;
        item.localPosition = Vector3.zero;
        item.localRotation = Quaternion.identity;
        item.transform.GetComponent<ItemHandler>().IsInBackpack = true;
        if(item.transform.name == "Key")
        {
            hasKey = true;
        }
    }
    public void Drop(Transform item)
    {
        itemInBackpack = null;
        item.SetParent(groundedItems.transform);
        item.transform.GetComponentInChildren<BoxCollider>().enabled = true;
        item.transform.GetComponent<Rigidbody>().isKinematic = false;
        item.transform.GetComponent<ItemHandler>().IsInBackpack = false;
        crossHair.DisplayDescription(string.Empty);
        crossHair.DisplayTitle(string.Empty);
        if(item.transform.name == "Key")
        {
            hasKey = false;
        }
    }
}
