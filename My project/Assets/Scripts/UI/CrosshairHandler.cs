using TMPro;
using UnityEngine;
using UnityEngine.ProBuilder.Shapes;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

public class CrosshairHandler : MonoBehaviour
{
    
    private TMP_Text chText;
    public GameObject playerCam;
    private TMP_Text titleText;
    private TMP_Text descriptionText;
    private Transform groundeditems;
    // public KeyCode pickUpKey = KeyCode.E;
    // public KeyCode doorInteract = KeyCode.F;

    void Start()
    {
        groundeditems = GameObject.Find("GroundedItems").transform;
        chText = GetComponent<TMP_Text>();
        titleText = transform.parent.Find("Title").GetComponent<TMP_Text>();
        descriptionText = transform.parent.Find("Description").GetComponent<TMP_Text>();
    
    }
    // void Update()
    // {
    //     Ray ray = new Ray(playerCam.transform.position + playerCam.transform.forward*0.1f, playerCam.transform.forward);
    //     if(Physics.Raycast(ray, out RaycastHit hit, maxDistance))
    //     {
    //         print( "Object name: " + hit.transform.name + "Object tag: " + hit.transform.tag);
    //         if (hit.transform.IsChildOf(groundeditems) && hit.transform.tag == "Item")
    //         {
    //             DisplayText($"{hit.transform.name} {pickUpKey.ToString()}");
    //         }
    //         else if(hit.transform.tag == "Door")
    //         {
    //             DisplayText($"Door {doorInteract}");
    //             if (Input.GetKeyDown(doorInteract))
    //             {
    //                 if( hit.transform.parent.GetComponent<Animator>().GetBool("isOpen") == false)
    //                 {
    //                     hit.transform.parent.GetComponent<Animator>().SetBool("isOpen", true);
    //                 }
    //                 else
    //                 {
    //                     hit.transform.parent.GetComponent<Animator>().SetBool("isOpen", false);
    //                 }
    //             }
    //         }
    //         else if (hit.transform.tag == "DoorLocked")
    //         {
    //             DisplayText($"Door (Locked) {doorInteract}");
    //         }
    //     }
    //     else
    //     {
    //         chText.enabled = false;
    //     }
        
    // }
    public void DisplayText(string HitText)
    {
        chText.enabled = true;
        chText.text = HitText;
        if(HitText == "None")
        {
            chText.enabled = false;
        }
    }
    public void DisplayDescription(string inputText)
    {
        descriptionText.text = inputText;
    }
    public void DisplayTitle(string inputText)
    {
        titleText.text = inputText;
    }
}
