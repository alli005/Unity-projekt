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
                text = ($"Door ({doorInteract.ToString()})");
                if (Input.GetKeyDown(doorInteract))
                {
                    hit.transform.parent.transform.GetComponent<DoorHandler>().DoorInteract();
                }
            }
            crossHair.DisplayText(text);
        }
    }
}
